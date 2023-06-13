import torch
from functools import partial
from torch.utils.data import DataLoader
from torchtext.data import to_map_style_dataset
from torchtext.data.utils import get_tokenizer
from torchtext.vocab import build_vocab_from_iterator
from torchtext.datasets import WikiText2, WikiText103
from torch.utils.data import *
import torch.utils.data
import os
import docx
import random 
import numpy as np
from torchtext.vocab import Vocab
from collections import Counter


MIN_WORD_FREQUENCY = 50
BATCH_SIZE = 128
SKIPGRAM_N_WORDS = 4
MAX_SEQUENCE_LENGTH = 256
NEGATIVE_SAMPLES = 10  # The number of negative samples to draw per input word.


def make_neg_sample_distribution(vocab, freq):
    stoi = vocab.get_stoi()
    freq[stoi['<unk>']] = min(freq.values()) # add this line
    freq = np.array([freq[stoi[word]] for word in vocab.get_itos()])
    freq = freq ** 0.75
    return freq / freq.sum()


class SkipGrams:
    def __init__(self, vocab: Vocab, tokenizer, freq):
        self.vocab = vocab
        self.tokenizer = tokenizer
        self.freq = freq
        self.neg_sample_distribution = make_neg_sample_distribution(vocab, freq)
        self.t = self._t()
        self.discard_probs = self._create_discard_dict()

    def _t(self):
        freq_list = []
        for word, freq in self.freq.items():
            freq_list.append(freq/len(self.freq))
        return np.percentile(freq_list, 85)
    
    def _create_discard_dict(self):
        discard_dict = {}
        for word,freq in self.freq.items():
            discard_prob = 1-np.sqrt(
                self.t / (freq/(len(self.freq) + self.t)))
            discard_dict[word] = discard_prob
        return discard_dict

    def collate_skipgram(self, batch, text_pipeline):
        batch_input, batch_output, batch_negative  = [], [], []
        for text in batch:
            text_tokens_ids = text_pipeline(text)

            if len(text_tokens_ids) < SKIPGRAM_N_WORDS * 2 + 1:
                continue

            for idx in range(len(text_tokens_ids) - SKIPGRAM_N_WORDS * 2):
                token_id_sequence = text_tokens_ids[idx : (idx + SKIPGRAM_N_WORDS * 2 + 1)]
                input_ = token_id_sequence.pop(SKIPGRAM_N_WORDS)
                outputs = token_id_sequence

                prb = random.random()
                del_pair = self.discard_probs[input_]
                if input_ == 0 or del_pair >= prb:
                    continue
                else:
                    for output in outputs:
                        prb = random.random()
                        del_pair = self.discard_probs[output]
                        if output == 0 or del_pair >= prb:
                            continue
                        else:
                            batch_input.append(input_)
                            batch_output.append(output)
                            # Draw negative samples.
                            negative_samples = np.random.choice(
                                len(self.vocab.get_stoi()),
                                size=NEGATIVE_SAMPLES,
                                replace=False,
                                p=self.neg_sample_distribution)
                            batch_negative.append(negative_samples)

        batch_input = torch.tensor(batch_input, dtype=torch.long)
        batch_output = torch.tensor(batch_output, dtype=torch.long)
        batch_negative = torch.tensor(batch_negative, dtype=torch.long)
        
        return batch_input, batch_output, batch_negative
    
def get_dataloader_and_vocab(vocab=None):
    data_iter = get_data_iterator()
    tokenizer = get_tokenizer("basic_english", language="en")

    vocab, freq = build_vocab(data_iter, tokenizer)
    
    text_pipeline = lambda x: vocab(tokenizer(x))
    skipgram = SkipGrams(vocab=vocab, tokenizer=tokenizer, freq=freq)

    collate_fn = skipgram.collate_skipgram

    dataloader = DataLoader(
        data_iter,
        batch_size=BATCH_SIZE,
        shuffle=True,
        collate_fn=partial(collate_fn, text_pipeline=text_pipeline),
        num_workers=0
    )
    return dataloader, vocab

def build_vocab(data_iter, tokenizer):
    # Convert iterator to list to reuse it
    data_iter = list(data_iter)

    # Build the vocab
    tokenized = map(tokenizer, data_iter)
    vocab = build_vocab_from_iterator(
        tokenized,
        specials=["<unk>"],
        min_freq=MIN_WORD_FREQUENCY,
    )
    vocab.set_default_index(vocab["<unk>"])

    # Build the frequency dictionary
    counter = Counter()
    for tokens in map(tokenizer, data_iter):  # reuse the list here
        counter.update(tokens)

    freq_dict = {vocab[token] : count for token, count in counter.items() if token in vocab} 

    return vocab, freq_dict

def get_data_iterator():
    # Get wiki DS
    data_iter_wiki = WikiText2(root="data/", split=("train"))
    data_iter_wiki = to_map_style_dataset(data_iter_wiki)

    # Get additional DS
    data_iter_additional = read_documents()
    data_iter_additional = to_map_style_dataset(data_iter_additional)
    data_iter = torch.utils.data.ConcatDataset([data_iter_wiki, data_iter_additional])

    return data_iter

def read_documents():
    curdir = os.path.dirname(os.path.abspath(__file__))
    path = os.path.join(curdir, "documents")
    data = []
    for filename in os.listdir(path):
        f = os.path.join(path, filename)
        if not f.endswith(".docx"):
            continue
        doc = docx.Document(f)
        for para in doc.paragraphs:
            data.append(para.text)
    return data
