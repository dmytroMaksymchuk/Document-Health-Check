import spacy
import sys
import json 

nlp = spacy.load('en_core_web_sm')

while True:
    input_data = sys.stdin.readline().strip().split('\" \"')
    s1 = input_data[0].strip('\"|\'')
    if s1 == "quit":
        exit(0)

    s2 = input_data[1].strip('\"|\'')
    
    doc1 = nlp(s1)
    doc2 = nlp(s2)

    result_obj = {"similarity": doc1.similarity(doc2)}
    print(json.dumps(result_obj), flush=True)