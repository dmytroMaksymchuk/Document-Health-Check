import math
import sys
import json

from torchmetrics.functional import word_error_rate
from transformers import AutoTokenizer, AutoModelForSeq2SeqLM

tokenizer = AutoTokenizer.from_pretrained("prithivida/informal_to_formal_styletransfer")
model = AutoModelForSeq2SeqLM.from_pretrained("prithivida/informal_to_formal_styletransfer")


def formalize(sentence):
    input_ids = tokenizer.encode(sentence, return_tensors="pt")
    outputs = model.generate(input_ids, max_length=512)
    return tokenizer.decode(outputs[0], skip_special_tokens=True)


def map_wer_to_grade(score):
    # logarithmic function
    score = (1 - math.log(1 + (score * 2), 2)) * 10 + 1
    score = max(min(10, score), 0)
    return score


if __name__ == '__main__':
    while True:
        text = sys.stdin.readline().strip().strip('\"|\'')
        if text == "quit":
            exit(0)
        correctedParagraph = ""
        sentences = text.split(".")
        if len(sentences[-1]) == 0:
            sentences = sentences[:-1]

        average_wer: float = 0
        for sentence in sentences:
            sentence += "."
            # calculate word error rate
            correctedSentence = formalize(sentence)
            correctedParagraph += correctedSentence + " "
            wer = word_error_rate(sentence, correctedSentence).item()
            average_wer += wer
        score = map_wer_to_grade(average_wer / len(sentences))
        scoreDict = {"score": score, "correctedParagraph": correctedParagraph}
        print(json.dumps(scoreDict), flush=True)
