import json

def get_vocabulary():
    vocabulary = {
        "word1": 10,
        "word2": 5,
        "word3": 3
    }
    return json.dumps(vocabulary)

output = {"vocab": get_vocabulary(), "batchX": 1, "batchY": 2}
print(get_vocabulary())