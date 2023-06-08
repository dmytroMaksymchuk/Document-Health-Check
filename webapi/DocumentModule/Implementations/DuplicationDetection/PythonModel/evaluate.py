import json
import numpy as np
import torch
import sys
import os
from model import SkipGram_Model
from torchtext import vocab
from torchtext.data.utils import get_tokenizer

def cosine_similarity(v1, v2):
    dot_product = np.dot(v1, v2)

    norm_a = np.linalg.norm(v1)

    norm_b = np.linalg.norm(v2)
    cosine_sim = dot_product / (norm_a * norm_b)

    return cosine_sim


def string_to_vec(text: str, embeddings, vocab):
    vec = np.zeros_like(embeddings[0])
    tokenizer = get_tokenizer("basic_english", language="en")
    input = tokenizer(text)
    stoi = vocab.get_itos()
    for word in input:
        if word in stoi:
            vec += embeddings[vocab[word]]

    if vec.all() == 0:
        return np.ones_like(embeddings[0])
    
    return vec / len(text.split())

python_folder = os.path.dirname(os.path.abspath(__file__))
model = torch.load(os.path.join(python_folder, "weights\\model\\model.pt"), map_location=torch.device('cpu'))
vocab = torch.load(os.path.join(python_folder, "weights\\model\\vocab.pt"), map_location=torch.device('cpu'))

embeddings = list(model.parameters())[0]
embeddings = embeddings.cpu().detach().numpy()

if __name__ == '__main__':
    while True:
        input_data = sys.stdin.readline().strip().split('\" \"')
        s1 = input_data[0].strip('\"|\'')
        if s1 == "quit":
            exit(0)

        s2 = input_data[1].strip('\"|\'')
        result_obj = {"similarity": cosine_similarity(string_to_vec(s1, embeddings, vocab), string_to_vec(s2, embeddings, vocab)).item()}
        print(json.dumps(result_obj), flush=True)
