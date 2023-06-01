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

MIN_WORD_FREQUENCY = 1
BATCH_SIZE = 96
CBOW_N_WORDS = 4
MAX_SEQUENCE_LENGTH = 256


def get_dataloader_and_vocab(vocab=None):
    data_iter = get_data_iterator()
    tokenizer = get_tokenizer("basic_english", language="en")

    if not vocab:
        vocab = build_vocab(data_iter, tokenizer)

    text_pipeline = lambda x: vocab(tokenizer(x))

    collate_fn = collate_cbow

    dataloader = DataLoader(
        data_iter,
        batch_size=BATCH_SIZE,
        shuffle=True,
        collate_fn=partial(collate_fn, text_pipeline=text_pipeline),
        num_workers=16
    )
    return dataloader, vocab


def build_vocab(data_iter, tokenizer):
    vocab = build_vocab_from_iterator(
        map(tokenizer, data_iter),
        specials=["<unk>"],
        min_freq=MIN_WORD_FREQUENCY,
    )
    vocab.set_default_index(vocab["<unk>"])
    return vocab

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
    path = os.path.join(os.curdir, "documents")
    data = []
    for filename in os.listdir(path):
        f = os.path.join(path, filename)
        if not f.endswith(".docx"):
            continue
        doc = docx.Document(f)
        for para in doc.paragraphs:
            data.append(para.text)
    return data

def collate_cbow(batch, text_pipeline):
    """
    Collate_fn for CBOW model to be used with Dataloader.
    `batch` is expected to be list of text paragrahs.
    
    Context is represented as N=CBOW_N_WORDS past words 
    and N=CBOW_N_WORDS future words.
    
    Long paragraphs will be truncated to contain
    no more that MAX_SEQUENCE_LENGTH tokens.
    
    Each element in `batch_input` is N=CBOW_N_WORDS*2 context words.
    Each element in `batch_output` is a middle word.
    """
    batch_input, batch_output = [], []
    for text in batch:
        text_tokens_ids = text_pipeline(text)

        if len(text_tokens_ids) < CBOW_N_WORDS * 2 + 1:
            continue

        if MAX_SEQUENCE_LENGTH:
            text_tokens_ids = text_tokens_ids[:MAX_SEQUENCE_LENGTH]

        for idx in range(len(text_tokens_ids) - CBOW_N_WORDS * 2):
            token_id_sequence = text_tokens_ids[idx : (idx + CBOW_N_WORDS * 2 + 1)]
            output = token_id_sequence.pop(CBOW_N_WORDS)
            input_ = token_id_sequence
            batch_input.append(input_)
            batch_output.append(output)

    batch_input = torch.tensor(batch_input, dtype=torch.long)
    batch_output = torch.tensor(batch_output, dtype=torch.long)
    return batch_input, batch_output
