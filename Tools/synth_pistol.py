"""Synthesizes the guard's pistol shot (no CC0 gun sound in the Kenney packs).

A shot is three layers, each a decaying envelope:
  crack  - band-limited white noise, very short (the muzzle blast)
  thump  - a low sine sweep (the body of the shot)
  tail   - low-passed noise that dies out slowly (the echo off the courtyard walls)
Writes three slightly different 16-bit mono WAVs so repeated shots do not sound identical.
Usage: python Tools/synth_pistol.py <output folder>
"""
import sys
import wave
from pathlib import Path

import numpy as np

RATE = 44100


def low_pass(signal, alpha):
    out = np.empty_like(signal)
    acc = 0.0
    for i, x in enumerate(signal):
        acc += alpha * (x - acc)
        out[i] = acc
    return out


def shot(seed):
    rng = np.random.default_rng(seed)
    t = np.arange(int(RATE * 0.9)) / RATE

    noise = rng.uniform(-1.0, 1.0, t.size)
    crack = (noise - low_pass(noise, 0.08)) * np.exp(-t / 0.012)

    freq = 140.0 * np.exp(-t / 0.05) + 45.0
    phase = 2.0 * np.pi * np.cumsum(freq) / RATE
    thump = np.sin(phase) * np.exp(-t / 0.07)

    tail = low_pass(rng.uniform(-1.0, 1.0, t.size), 0.05) * np.exp(-t / (0.22 + 0.03 * seed)) * 3.0

    mix = 0.9 * crack + 0.8 * thump + 0.45 * tail
    attack = np.clip(t / 0.0008, 0.0, 1.0)  # no click at sample 0
    mix *= attack
    return mix / np.max(np.abs(mix)) * 0.95


def write(path, samples):
    data = (samples * 32767.0).astype(np.int16)
    with wave.open(str(path), "wb") as wav:
        wav.setnchannels(1)
        wav.setsampwidth(2)
        wav.setframerate(RATE)
        wav.writeframes(data.tobytes())


if __name__ == "__main__":
    folder = Path(sys.argv[1])
    folder.mkdir(parents=True, exist_ok=True)
    for i in range(3):
        write(folder / f"pistol_shot_{i:03d}.wav", shot(i))
    print("wrote 3 shots to", folder)
