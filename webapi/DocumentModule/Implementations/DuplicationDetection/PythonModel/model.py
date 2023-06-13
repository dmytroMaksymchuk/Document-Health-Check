import torch.nn as nn

EMBED_DIMENSION = 300
EMBED_MAX_NORM = 1

class SkipGram_Model(nn.Module):
    """
    Implementation of Skip-Gram model described in paper:
    https://arxiv.org/abs/1301.3781
    """
    def __init__(self, vocab_size: int):
        super(SkipGram_Model, self).__init__()
        self.input_embeddings = nn.Embedding(
            num_embeddings=vocab_size,
            embedding_dim=EMBED_DIMENSION,
            max_norm=EMBED_MAX_NORM,
        )
        self.output_embeddings = nn.Embedding(
            num_embeddings=vocab_size,
            embedding_dim=EMBED_DIMENSION,
        )

    def forward(self, input_words, output_words, negative_words):
        input_vectors = self.input_embeddings(input_words)
        output_vectors = self.output_embeddings(output_words)
        negative_vectors = self.output_embeddings(negative_words)

        return input_vectors, output_vectors, negative_vectors