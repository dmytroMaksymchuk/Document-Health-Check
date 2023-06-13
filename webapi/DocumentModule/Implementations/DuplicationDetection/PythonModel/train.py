import os
import torch
import torch.nn as nn
import torch.optim as optim
from torch.optim.lr_scheduler import LambdaLR
from model import SkipGram_Model
from dataloader import get_dataloader_and_vocab
import numpy as np
from dataloader import SkipGrams
import time

epochs = 30
lr = 0.025


loss = {"train": [], "val": []}

def neg_sample_loss(input_vectors, output_vectors, negative_vectors):
    batch_size = input_vectors.shape[0]
    output_vectors = output_vectors.unsqueeze(1)
    out_loss = torch.bmm(output_vectors, input_vectors.unsqueeze(2)).sigmoid().log()
    out_loss = out_loss.squeeze().mean()

    neg_loss = torch.bmm(negative_vectors.neg(), input_vectors.unsqueeze(2)).sigmoid().log()
    neg_loss = neg_loss.squeeze().sum(1).mean()

    return -(out_loss + neg_loss)

def train():
    # Make directory to store the model 
    try:
        os.makedirs("weights/model")
        print("Created weights folder to output model")
    except OSError as error:
         print("Found weights folder to output model")
    train_dataloader, vocab = get_dataloader_and_vocab()
    val_dataloader, _ = get_dataloader_and_vocab(vocab=vocab)

    vocab_size = len(vocab.get_stoi())
    print(f"Vocabulary size: {vocab_size}")

    device = torch.device("cuda" if torch.cuda.is_available() else "cpu")

    model = SkipGram_Model(vocab_size).to(device)

    criterion = neg_sample_loss
    optimizer = optim.Adam(model.parameters(), lr=lr)

    lr_lambda = lambda epoch: (epochs - epoch) / epochs
    lr_scheduler = LambdaLR(optimizer, lr_lambda=lr_lambda)

    print(f"Using {device}\nGPU Available: {torch.cuda.is_available()}")

    for epoch in range(epochs):
        start = time.time()
        train_epoch(model, train_dataloader, device, optimizer)
        validate_epoch(model, val_dataloader, device, optimizer)
        print(f"Epoch took: {time.time() - start} seconds")
        print(
            "Epoch: {}/{}, Train Loss={:.5f}, Val Loss={:.5f}".format(
                epoch + 1,
                epochs,
                loss["train"][-1],
                loss["val"][-1],
            )
        )
        lr_scheduler.step()
    
    torch.save(model, os.path.join("weights/model", "model.pt"))
    torch.save(vocab, os.path.join("weights/model", "vocab.pt"))

def train_epoch(model, train_dataloader, device, optimizer):
    model.train()
    running_loss = []

    for i, (inputs, outputs, negatives) in enumerate(train_dataloader, 1):
        inputs, outputs, negatives = inputs.to(device), outputs.to(device), negatives.to(device)

        optimizer.zero_grad(set_to_none= True)
        input_vectors, output_vectors, negative_vectors = model(inputs, outputs, negatives)
        losss = neg_sample_loss(input_vectors, output_vectors, negative_vectors)
        losss.backward()
        optimizer.step()

        running_loss.append(losss.item())

    epoch_loss = np.mean(running_loss)
    loss["train"].append(epoch_loss)

def validate_epoch(model, val_dataloader, device):
    model.eval()
    running_loss = []

    with torch.no_grad():
        for i, (inputs, outputs, negatives) in enumerate(val_dataloader, 1):
            inputs, outputs, negatives = inputs.to(device), outputs.to(device), negatives.to(device)

            input_vectors, output_vectors, negative_vectors = model(inputs, outputs, negatives)
            losss = neg_sample_loss(input_vectors, output_vectors, negative_vectors)

            running_loss.append(losss.item())

    epoch_loss = np.mean(running_loss)
    loss["val"].append(epoch_loss)

#os.environ['CUDA_LAUNCH_BLOCKING'] = "1"
train()
