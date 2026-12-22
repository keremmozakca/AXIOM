"""Synthesises AXIOM's ambient loops (ROADMAP Faz 4: wind, clock tower, Tesla hum) as 16-bit mono WAV files.

Everything is made from numbers, so the sounds are original (no licence to credit). Noise is shaped in the
frequency domain: a spectrum of random phases is filtered and turned back with an inverse FFT, which makes the
result exactly periodic, so each loop joins itself without a click. Run:
    python Tools/Audio/synth_ambience.py            (writes Assets/_Project/Audio/Ambience/*.wav)
"""
import os
import wave

import numpy as np

RATE = 44100
OUT = os.path.join(os.path.dirname(__file__), "..", "..", "Assets", "_Project", "Audio", "Ambience")
rng = np.random.default_rng(4213)  # fixed seed: the same files every run


def shaped_noise(seconds, gain_of_freq):
    """Periodic noise whose spectrum follows gain_of_freq(f)."""
    n = int(seconds * RATE)
    freqs = np.fft.rfftfreq(n, 1 / RATE)
    phases = np.exp(2j * np.pi * rng.random(len(freqs)))
    spectrum = phases * gain_of_freq(np.maximum(freqs, 1.0))
    spectrum[0] = 0
    signal = np.fft.irfft(spectrum, n)
    return signal / np.max(np.abs(signal))


def band(f, low, high, slope=1.0):
    """Smooth band-pass gain with a 1/f^slope tilt (pink-ish inside the band)."""
    return (1 / (1 + (low / f) ** 4)) * (1 / (1 + (f / high) ** 4)) / f ** (slope * 0.5)


def periodic_lfo(seconds, cycles, depth, seed_phase=0.0):
    """Slow wobble made of sines with whole cycles per loop, so it loops too."""
    t = np.arange(int(seconds * RATE)) / RATE
    wobble = sum(np.sin(2 * np.pi * c * t / seconds + seed_phase * c) / c for c in cycles)
    wobble /= np.max(np.abs(wobble))
    return 1 - depth + depth * (0.5 + 0.5 * wobble)


def save(name, signal, peak_db=-3.0):
    os.makedirs(OUT, exist_ok=True)
    signal = signal / np.max(np.abs(signal)) * 10 ** (peak_db / 20)
    path = os.path.join(OUT, name)
    with wave.open(path, "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(RATE)
        w.writeframes((signal * 32767).astype(np.int16).tobytes())
    print(f"{path}  {len(signal) / RATE:.1f} s")


def wind(seconds=30.0):
    """Night wind: a low roar plus a thin whistle, both breathing in slow gusts."""
    roar = shaped_noise(seconds, lambda f: band(f, 60, 700))
    whistle = shaped_noise(seconds, lambda f: np.exp(-((f - 850) / 120) ** 2))
    gusts = periodic_lfo(seconds, [1, 2, 3, 5], 0.75, 0.7)
    whine = periodic_lfo(seconds, [2, 3, 7], 0.9, 2.1)
    return roar * gusts + 0.25 * whistle * whine * gusts


def room_tone(seconds=20.0):
    """A big stone hall at night: a deep, almost still rumble with a breath of air."""
    rumble = shaped_noise(seconds, lambda f: band(f, 25, 180, 1.5))
    air = shaped_noise(seconds, lambda f: band(f, 400, 4000))
    return rumble * periodic_lfo(seconds, [1, 2], 0.3) + 0.08 * air


def tesla_hum(seconds=10.0, crackles=14):
    """Mains hum of a Tesla coil: 50 Hz and its harmonics, slightly clipped, with sparks crackling now and then."""
    t = np.arange(int(seconds * RATE)) / RATE
    hum = sum(np.sin(2 * np.pi * 50 * k * t) / k ** 1.2 for k in range(1, 12))
    hum = np.tanh(1.6 * hum / np.max(np.abs(hum)))  # the buzz of an overloaded coil
    hum *= periodic_lfo(seconds, [3, 5], 0.15)
    crackle = np.zeros_like(t)
    hiss = shaped_noise(seconds, lambda f: band(f, 2500, 12000))
    for start in rng.uniform(0, seconds - 0.2, crackles):
        i = int(start * RATE)
        length = int(rng.uniform(0.01, 0.06) * RATE)
        crackle[i:i + length] += hiss[i:i + length] * np.exp(-np.linspace(0, 6, length))
    return hum + 0.6 * crackle


def clock_tick(seconds=2.0):
    """The tower clock's escapement: a bright tick, then a lower tock a second later."""
    out = np.zeros(int(seconds * RATE))
    click = shaped_noise(0.05, lambda f: band(f, 1500, 9000))
    for start, pitch in ((0.0, 2600.0), (1.0, 1900.0)):
        n = int(0.09 * RATE)
        t = np.arange(n) / RATE
        body = np.sin(2 * np.pi * pitch * t) * np.exp(-t * 55) + 0.4 * np.sin(2 * np.pi * pitch * 2.7 * t) * np.exp(-t * 90)
        i = int(start * RATE)
        out[i:i + n] += body
        out[i:i + len(click)] += 0.5 * click * np.exp(-np.linspace(0, 8, len(click)))
    return out


def crickets(seconds=16.0):
    """Two crickets in the courtyard hedges: short pulsed chirps at their own pitch and pace."""
    out = np.zeros(int(seconds * RATE))
    for pitch, gap, level in ((4600.0, (0.55, 1.2), 1.0), (4150.0, (0.8, 1.7), 0.6)):
        at = rng.uniform(0, 0.5)
        while at < seconds - 0.2:
            for pulse in range(int(rng.integers(3, 5))):
                n = int(0.016 * RATE)
                t = np.arange(n) / RATE
                i = int((at + pulse * 0.032) * RATE)
                out[i:i + n] += level * np.sin(2 * np.pi * pitch * t) * np.sin(np.pi * t / t[-1]) ** 2
            at += rng.uniform(*gap)
    return out + 0.02 * shaped_noise(seconds, lambda f: band(f, 300, 3000))


def city_hum(seconds=24.0):
    """The occupied city in the valley, heard from the hill: a low murmur, a factory press and a far tram bell."""
    n = int(seconds * RATE)
    murmur = shaped_noise(seconds, lambda f: band(f, 70, 420, 1.4)) * periodic_lfo(seconds, [1, 3, 4], 0.35, 1.3)
    thump = np.zeros(n)
    beat = shaped_noise(0.5, lambda f: band(f, 30, 130, 1.0))
    for k in range(16):                                    # one press stroke every 1.5 s, so the loop closes
        i = int(k * 1.5 * RATE)
        thump[i:i + len(beat)] += beat * np.exp(-np.linspace(0, 7, len(beat))) * (1.0 if k % 2 == 0 else 0.7)
    bell = np.zeros(n)
    for start in (7.2, 7.9, 18.4):
        t = np.arange(int(1.6 * RATE)) / RATE
        ring = sum(np.sin(2 * np.pi * 940 * r * t) * np.exp(-t * d) / w for r, d, w in ((1.0, 3.0, 1), (2.41, 5.0, 2), (3.9, 8.0, 4)))
        i = int(start * RATE)
        bell[i:i + len(t)] += ring
    return murmur + 0.45 * thump + 0.035 * bell


if __name__ == "__main__":
    save("AMB_Wind.wav", wind())
    save("AMB_RoomTone.wav", room_tone())
    save("AMB_TeslaHum.wav", tesla_hum())
    save("AMB_ClockTick.wav", clock_tick())
    save("AMB_Crickets.wav", crickets(), -6.0)
    save("AMB_City.wav", city_hum(), -6.0)
