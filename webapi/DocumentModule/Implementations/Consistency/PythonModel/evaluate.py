import numpy as np
import torch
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
    for word in input:
        if word in vocab.get_itos():
            vec += embeddings[vocab[word]]

    return vec / len(text.split())


model = torch.load("weights/model/model.pt")
vocab = torch.load("weights/model/vocab.pt")

embeddings = list(model.parameters())[0]
embeddings = embeddings.cpu().detach().numpy()

s1 = """
The bright sun warmed the tranquil beach, as the gentle waves softly lapped the shore.
"""


s2 = """
The cheerful sun heated the serene coastline, as the calm waves gently brushed the sand.
"""

print(cosine_similarity(string_to_vec(s1, embeddings, vocab), string_to_vec(s2, embeddings, vocab)))
