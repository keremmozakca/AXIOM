"""The noise of the radio that reads AXIOM's manifesto in the closing film (P5): hiss, crackle and a whistle while somebody
tunes in, a softer bed under the voice, a click when it is switched off. One file as long as the film, so that it never repeats.

Usage: python Tools/Audio/synth_radio.py [seconds]   (writes Assets/_Project/Audio/SFX/World/radio_static.wav)
"""
import os
import sys

import numpy as np
import soundfile as sf
from scipy.signal import butter, sosfilt

RATE = 24000
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "_Project", "Audio", "SFX", "World", "radio_static.wav")


def band(x, low, high):
    return sosfilt(butter(2, [low, high], "bandpass", fs=RATE, output="sos"), x)


def main(seconds):
    rng = np.random.default_rng(1942)
    n = int(seconds * RATE)
    t = np.arange(n) / RATE

    # Hiss that breathes slowly, like a station from far away.
    slow = np.interp(t, np.arange(0, seconds + 1, 0.8), rng.uniform(0.55, 1.0, int(seconds / 0.8) + 3)[:len(np.arange(0, seconds + 1, 0.8))])
    hiss = band(rng.standard_normal(n), 500, 5200) * 0.05 * slow

    # Crackle: single sparks, some of them in groups.
    sparks = np.zeros(n)
    at = 0.0
    while at < seconds - 0.1:
        at += rng.exponential(0.16)
        for _ in range(rng.integers(1, 5) if rng.random() < 0.2 else 1):
            i = int(at * RATE)
            length = int(rng.uniform(0.0008, 0.004) * RATE)
            if i + length < n:
                sparks[i:i + length] += rng.standard_normal(length) * np.exp(-np.linspace(0, 5, length)) * rng.uniform(0.08, 0.5) ** 1.5
            at += rng.uniform(0.004, 0.02)
    sparks = band(sparks, 700, 6000)

    # Tuning in: loud noise and a whistle that falls into the station (1.4 s).
    tuning = np.clip(1 - t / 1.4, 0, 1)
    whistle = 250 + 2300 * tuning ** 2 + 120 * np.sin(2 * np.pi * 3.1 * t)
    tune = np.sin(2 * np.pi * np.cumsum(whistle) / RATE) * 0.07 * np.sqrt(tuning) + band(rng.standard_normal(n), 300, 4500) * 0.2 * tuning

    hum = 0.006 * np.sin(2 * np.pi * 100 * t) + 0.003 * np.sin(2 * np.pi * 200 * t)
    out = hiss + 0.9 * sparks + tune + hum
    out[:int(0.15 * RATE)] *= np.linspace(0, 1, int(0.15 * RATE))

    # The switch: a click, a short thump, silence.
    off = n - int(0.45 * RATE)
    k = np.arange(n - off) / RATE
    out[off:] = 0.35 * rng.standard_normal(n - off) * np.exp(-k * 700) + 0.25 * np.sin(2 * np.pi * 85 * k) * np.exp(-k * 38)
    out = np.tanh(out * 1.6) * 0.6
    sf.write(OUT, out, RATE, subtype="PCM_16")
    print(f"radio_static.wav {seconds:.1f} s, peak {np.max(np.abs(out)):.2f}, bed {20 * np.log10(np.sqrt(np.mean(out[4 * RATE:off] ** 2))):.0f} dB")


if __name__ == "__main__":
    main(float(sys.argv[1]) if len(sys.argv) > 1 else 40.0)
