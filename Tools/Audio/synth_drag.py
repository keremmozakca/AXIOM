"""Synthesizes the two cloth sounds of hiding a body (P3), as nothing in the Kenney packs fits.

  body_drag_*    : boots and a heavy coat scraping over stone for 0.75 s: band-limited noise whose loudness wobbles while the
                   weight sticks and slips, with a few low knocks of the heels.
  canvas_cover_* : a heavy sheet thrown over something: a swish that rises and falls, then a soft landing.
Writes 16-bit mono WAVs. Usage: python Tools/Audio/synth_drag.py Assets/_Project/Audio/SFX/World
"""
import sys
import wave
from pathlib import Path

import numpy as np

RATE = 44100


def band(rng, seconds, low, high):
    """White noise with everything outside low..high Hz faded out."""
    n = int(RATE * seconds)
    spectrum = np.fft.rfft(rng.uniform(-1, 1, n))
    f = np.fft.rfftfreq(n, 1 / RATE)
    shape = 1 / (1 + (low / np.maximum(f, 1)) ** 4) / (1 + (f / high) ** 4)
    out = np.fft.irfft(spectrum * shape, n)
    return out / np.max(np.abs(out))


def wobble(rng, n, per_second):
    knots = rng.uniform(0.25, 1.0, max(4, int(n / RATE * per_second)))
    return np.interp(np.linspace(0, len(knots) - 1, n), np.arange(len(knots)), knots)


def drag(seed):
    rng = np.random.default_rng(seed)
    seconds = 0.75
    n = int(RATE * seconds)
    t = np.arange(n) / RATE
    envelope = np.clip(t / 0.09, 0, 1) * np.clip((seconds - t) / 0.22, 0, 1)
    scrape = band(rng, seconds, 350, 1900) * wobble(rng, n, 26) + 0.5 * band(rng, seconds, 90, 380) * wobble(rng, n, 9)
    knocks = np.zeros(n)
    for at in rng.uniform(0.05, 0.5, 2):
        d = np.maximum(t - at, 0)
        knocks += (t >= at) * np.sin(2 * np.pi * 105 * d) * np.exp(-d / 0.035)
    return (0.7 * scrape * envelope + 0.45 * knocks) * envelope ** 0.3


def cover(seed):
    rng = np.random.default_rng(100 + seed)
    seconds = 0.8
    n = int(RATE * seconds)
    t = np.arange(n) / RATE
    swish = band(rng, seconds, 500, 4200) * np.exp(-((t - 0.2) / 0.1) ** 2) * wobble(rng, n, 40)
    settle = band(rng, seconds, 200, 1500) * np.exp(-np.maximum(t - 0.33, 0) / 0.12) * (t > 0.3) * wobble(rng, n, 30)
    thud = (t >= 0.33) * np.sin(2 * np.pi * 80 * np.maximum(t - 0.33, 0)) * np.exp(-np.maximum(t - 0.33, 0) / 0.05)
    return (swish + 0.6 * settle + 0.5 * thud) * np.clip((seconds - t) / 0.1, 0, 1)


def write(path, samples):
    samples = samples / np.max(np.abs(samples)) * 0.8
    with wave.open(str(path), "wb") as wav:
        wav.setnchannels(1)
        wav.setsampwidth(2)
        wav.setframerate(RATE)
        wav.writeframes((samples * 32767).astype(np.int16).tobytes())


if __name__ == "__main__":
    folder = Path(sys.argv[1])
    for i in range(4):
        write(folder / f"body_drag_{i:03d}.wav", drag(i))
    for i in range(2):
        write(folder / f"canvas_cover_{i:03d}.wav", cover(i))
