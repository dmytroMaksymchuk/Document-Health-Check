import math
import sys
import json

from torchmetrics.functional import word_error_rate
from transformers import AutoTokenizer, AutoModelForSeq2SeqLM


def formalize(sentence):
    tokenizer = AutoTokenizer.from_pretrained("prithivida/informal_to_formal_styletransfer")
    model = AutoModelForSeq2SeqLM.from_pretrained("prithivida/informal_to_formal_styletransfer")

    input_ids = tokenizer.encode(sentence, return_tensors="pt")
    outputs = model.generate(input_ids, max_length=512)
    return tokenizer.decode(outputs[0], skip_special_tokens=True)


def map_wer_to_grade(score):
    # logarithmic function
    score = (1 - math.log(1 + (score * 2), 2)) * 10 + 1
    score = max(min(10, score), 0)
    return score


if __name__ == '__main__':
    args = sys.argv[1:]
    if len(args) == 0:
        print("Please provide a sentence to be formalized.")
        exit(0)
    text = args[0]
    sentences = text.split(".")

    average_wer: float = 0
    for sentence in sentences[:-1]:
        sentence += "."
        # calculate word error rate
        wer = word_error_rate(sentence, formalize(sentence)).item()
        average_wer += wer
    score = map_wer_to_grade(average_wer / len(sentences))
    scoreDict = {"score": score}
    print(json.dumps(scoreDict))