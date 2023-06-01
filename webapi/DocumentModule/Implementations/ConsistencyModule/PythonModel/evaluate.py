import numpy as np


def cosine_similarity(v1, v2):
    dot_product = np.dot(v1, v2)

    norm_a = np.linalg.norm(v1)

    norm_b = np.linalg.norm(v2)

    cosine_sim = dot_product / (norm_a * norm_b)

    return cosine_sim


def string_to_vec(text: str, embeddings, vocab):
    vec = np.zeros_like(embeddings[0])

    for word in text.split():
        if word in vocab:
            vec += embeddings[vocab[word]]

    return vec / len(text.split())

