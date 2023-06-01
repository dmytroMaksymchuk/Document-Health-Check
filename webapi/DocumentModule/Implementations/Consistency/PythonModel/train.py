import os
import torch
import torch.nn as nn
import torch.optim as optim
from torch.optim.lr_scheduler import LambdaLR
from model import SkipGram_Model
from dataloader import get_dataloader_and_vocab
import numpy as np
from dataloader import SkipGrams
epochs = 5
lr = 0.025


loss = {"train": [], "val": []}

def train():
    # Make directory to store the model 
    try:
        os.makedirs("weights/model")
        print("Created weights folder to output model")
    except OSError as error:
         print("found weights folder to output model")
    train_dataloader, vocab = get_dataloader_and_vocab()
    val_dataloader, _ = get_dataloader_and_vocab(vocab=vocab)

    vocab_size = len(vocab.get_stoi())
    print(f"Vocabulary size: {vocab_size}")

    model = SkipGram_Model(vocab_size)

    criterion = nn.CrossEntropyLoss()
    optimizer = optim.Adam(model.parameters(), lr=lr)

    lr_lambda = lambda epoch: (epochs - epoch) / epochs
    lr_scheduler = LambdaLR(optimizer, lr_lambda=lr_lambda)
    device = torch.device("cuda" if torch.cuda.is_available() else "cpu")
    
    for epoch in range(epochs):
        train_epoch(model, train_dataloader, device, optimizer, criterion)
        validate_epoch(model, val_dataloader, device, optimizer, criterion)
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

def train_epoch(model, train_dataloader, device, optimizer, criterion):
        model.train()
        running_loss = []

        for i, batch_data in enumerate(train_dataloader, 1):
            inputs = batch_data[0].to(device)
            labels = batch_data[1].to(device)

            optimizer.zero_grad(set_to_none= True)
            outputs = model(inputs)
            losss = criterion(outputs, labels)
            losss.backward()
            optimizer.step()

            running_loss.append(losss.item())

        epoch_loss = np.mean(running_loss)
        loss["train"].append(epoch_loss)

def validate_epoch(model, val_dataloader, device, optimizer, criterion):
        model.eval()
        running_loss = []

        with torch.no_grad():
            for i, batch_data in enumerate(val_dataloader, 1):
                inputs = batch_data[0].to(device)
                labels = batch_data[1].to(device)

                outputs = model(inputs)
                losss = criterion(outputs, labels)

                running_loss.append(losss.item())

        epoch_loss = np.mean(running_loss)
        loss["val"].append(epoch_loss)

train()
