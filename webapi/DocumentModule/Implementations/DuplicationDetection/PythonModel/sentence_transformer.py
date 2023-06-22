import torch
import json
import sys
from sentence_transformers import SentenceTransformer, util

model_name = 'all-MiniLM-L6-v2'
model = SentenceTransformer(model_name)

with torch.no_grad():
    while True:
        input_data = sys.stdin.readline().strip().split('\" \"')
        s1 = input_data[0].strip('\"|\'')
        if s1 == "quit":
            exit(0)

        s2 = input_data[1].strip('\"|\'')
        
        embeddings = model.encode([s1, s2], convert_to_tensor=True)
        similarity_score = util.pytorch_cos_sim(embeddings[0], embeddings[1])

        average_similarity_score = similarity_score.mean().item()
        result_obj={"similarity": average_similarity_score}
        print(json.dumps(result_obj), flush=True)