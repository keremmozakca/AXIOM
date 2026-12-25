"""Speaks AXIOM's story lines (P1) with three open text-to-speech models and writes one WAV per line.

The words come from Data/Localization/AXIOM_Texts.csv, so a changed text only needs this script again. Every character has a
voice of its own, and the groups use different models, so that no two people sound alike:
    Lenz, Kessler           Pocket TTS (Kyutai), ready voices from LibriVox readers (CC0)       CC BY 4.0
    Lucian, Clara           Kokoro-82M, ready voices                                            Apache 2.0
    officer, Hale, Marsh    Piper, en_GB vctk, one speaker each (like the guards)               CC BY 4.0
    AXIOM (the manifesto)   Lucian's voice, a little deeper behind the mask, out of a radio
and in German:
    Lenz, Kessler           Pocket TTS, German model, the same two voices as in English         CC BY 4.0
    Lucian                  Piper, thorsten (Thorsten Müller gave his voice to everybody)       CC0
    Clara                   Piper, kerstin                                                      CC0
    officer, Hale, Marsh    Piper, mls (LibriVox readers), one speaker each (like the guards)   CC BY 4.0
Only ready voices are used, nobody's voice is copied. The places (hall, room, loudspeaker) are effects made here with numpy.

The models live outside the project (MODELS). Run with their Python:
    env/Scripts/python.exe Tools/Audio/make_voices.py [EN|DE] [part of a key ...]      then in Unity: AXIOM/Setup/25
A line must fit the time it is shown: the limits are read from OpeningScript.cs and PrologueTimelineBuilder.cs.
"""
import csv
import os

os.environ.setdefault("OMP_NUM_THREADS", "4")  # Unity is open next to it
os.environ.setdefault("OPENBLAS_NUM_THREADS", "2")
import re
import sys

import numpy as np
import soundfile as sf
from scipy.signal import butter, fftconvolve, resample_poly, sosfilt

MODELS = os.environ.get("AXIOM_VOICES", os.path.expanduser("~/axiom-voices"))
os.environ.setdefault("HF_HOME", os.path.join(MODELS, "hf"))
PROJECT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "_Project")
RATE = 24000
TEMPO = {"DE": 4.4}  # syllables per second, pauses not counted: the German models read faster than the English ones (about 4.2)
THOUGHTS = {"EN": -18.0, "DE": -16.0}   # dB: Lucian speaks over the music of the film, so he is louder; his German voice is deep
ECHO = 0.35   # seconds of echo after the last word; they count when a line must fit its time

VCTK, MLS = "en_GB-vctk-medium", "de_DE-mls-medium"

# language -> character -> (model, voice, speed, pitch): pitch below 1 = deeper and a little slower
CASTS = {"EN": {
    "lucian": ("kokoro", "bm_fable", 0.86, 1.0),
    "axiom": ("kokoro", "bm_fable", 0.69, 0.95),
    "clara": ("kokoro", "bf_isabella", 0.8, 1.0),
    "lenz": ("pocket", "stuart_bell", 1.0, 1.0),
    "kessler": ("pocket", "peter_yearsley", 1.0, 0.96),
    "officer": ("piper", (VCTK, 60), 0.74, 0.94),   # the officer's own barks use this speaker, too
    "hale": ("piper", (VCTK, 12), 0.92, 0.95),      # p270
    "marsh": ("piper", (VCTK, 9), 0.86, 0.93),      # p286
    "guard_95": ("piper", (VCTK, 95), 1.05, 1.0), "guard_60": ("piper", (VCTK, 60), 1.05, 1.0), "guard_76": ("piper", (VCTK, 76), 1.05, 1.0),
}, "DE": {
    "lucian": ("piper", ("de_DE-thorsten-medium", None), 0.9, 1.0),
    "axiom": ("piper", ("de_DE-thorsten-medium", None), 0.86, 0.96),
    "clara": ("piper", ("de_DE-kerstin-medium", None), 0.82, 1.0),
    "lenz": ("pocket", "stuart_bell", 1.0, 1.0),
    "kessler": ("pocket", "peter_yearsley", 1.0, 0.96),
    "officer": ("piper", (MLS, 20), 1.4, 0.94),
    "hale": ("piper", (MLS, 7), 1.2, 1.0),
    "marsh": ("piper", (MLS, 112), 0.74, 0.97),
    "guard_95": ("piper", (MLS, 95), 1.4, 1.0), "guard_20": ("piper", (MLS, 20), 1.4, 1.0), "guard_81": ("piper", (MLS, 81), 1.2, 1.0),
}}

SPEAKERS = {  # who says it, and where
    "opening.": ("lucian", "thought"), "closing.": ("axiom", "radio"), "announce.": ("kessler", "loudspeaker"), "note.": ("lenz", "memory"),
    "prologue.": ("lenz", "hall"), "prologue.over": ("kessler", "hall"), "prologue.hands": ("kessler", "hall"),
    "prologue.page": ("lenz", "near"), "prologue.book": ("clara", "near"),
    "meeting.week": ("officer", "room"), "meeting.hold": ("officer", "room"), "meeting.burn": ("hale", "room"), "meeting.optics": ("marsh", "room"),
}

SPOKEN = {"EN": {  # where the ear needs other words than the eye
    "prologue.formula": "On the board: one over F, equals one over U, plus one over V. F is the focal length.",
    "opening.therefore": "Therefore...",
}, "DE": {
    "prologue.formula": "An der Tafel: eins durch eff gleich eins durch uh plus eins durch fau. Eff ist die Brennweite.",
    "opening.therefore": "Daraus folgt.",
}}


def read_lines(language):
    with open(os.path.join(PROJECT, "Data", "Localization", "AXIOM_Texts.csv"), encoding="utf-8-sig", newline="") as f:
        texts = {row[0]: row[1 if language == "EN" else 2] for row in csv.reader(f, delimiter=";") if row}
    lines = []
    for key, text in texts.items():
        match = max((p for p in SPEAKERS if key.startswith(p)), key=len, default=None)
        if match is None or key == "note.title" or key.startswith("closing.qed"):
            continue
        spoken = SPOKEN[language].get(key) or re.sub(r"\([^)]*\)\s*", "", text).replace("HELIOS", "Helios")
        lines.append((key, spoken, *SPEAKERS[match]))
    return lines, texts


def limits():
    """Seconds each line may last, from the scripts that show it."""
    found = {}
    number = r"([\d.]+)f(?: \+ r)?"
    for name in ("OpeningScript.cs", "ClosingScript.cs", "PrologueTimelineBuilder.cs"):
        if not os.path.exists(os.path.join(PROJECT, "Editor", "Story", name)):
            continue
        with open(os.path.join(PROJECT, "Editor", "Story", name), encoding="utf-8-sig") as f:
            source = f.read()
        for start, end, key in re.findall(r"\((?:talk, )?" + number + ", " + number + r', (?:"speaker\.\w+", )?"((?:opening|closing|prologue)\.\w+)"\)', source):
            found[key] = float(end) - float(start)
    return found


# ---------- The three models ----------

class Voices:
    def __init__(self, language):
        self.models = {}
        self.language = language

    def speak(self, text, who, take=0, faster=1.0):
        model, voice, speed, pitch = CASTS[self.language][who]
        audio, rate = getattr(self, model)(text, voice, speed * faster / pitch, take)
        audio = np.asarray(audio, dtype=np.float64).squeeze()
        audio = trim(change_rate(audio, rate * pitch, RATE))
        return tighten(audio, 0.35) if isinstance(voice, tuple) and voice[0] == MLS else audio  # LibriVox readers rest long

    def calm(self, text, who, take=0):
        """The line at the TEMPO of its language: Piper reads it again more slowly. (Pocket TTS has no speed; main() stretches it.)"""
        audio, wanted = self.speak(text, who, take), TEMPO.get(self.language)
        if wanted is None:
            return audio
        best, faster = audio, 1.0
        for _ in range(5):   # no reading is like the one before; the one closest to the tempo stays, a slow one is left alone
            faster = min(1.0, faster * wanted / tempo(audio, text))
            if faster == 1.0:
                break
            audio = self.speak(text, who, take, faster)
            if abs(tempo(audio, text) - wanted) < abs(tempo(best, text) - wanted):
                best = audio
        return best

    def kokoro(self, text, voice, speed, take):
        if "kokoro" not in self.models:
            from kokoro_onnx import Kokoro
            self.models["kokoro"] = Kokoro(f"{MODELS}/kokoro/kokoro-v1.0.onnx", f"{MODELS}/kokoro/voices-v1.0.bin")
        return self.models["kokoro"].create(text, voice=voice, speed=speed, lang="en-gb")

    def piper(self, text, voice, speed, take):
        from piper_tts import PiperVoice, SynthesisConfig
        name, speaker = voice
        if name not in self.models:
            self.models[name] = PiperVoice.load(f"{MODELS}/piper/{name}.onnx")
        config = SynthesisConfig(speaker_id=speaker, length_scale=1 / speed)
        chunks = list(self.models[name].synthesize(text, syn_config=config))
        rest = np.zeros(int(0.12 * chunks[0].sample_rate))   # a breath between two sentences
        return np.concatenate([part for c in chunks for part in (c.audio_float_array, rest)]), chunks[0].sample_rate

    def pocket(self, text, voice, speed, take):
        import torch
        if "pocket" not in self.models:
            from pocket_tts import TTSModel
            model = TTSModel.load_model(language="english" if self.language == "EN" else "german")
            self.models["pocket"] = (model, {})
        model, states = self.models["pocket"]
        if voice not in states:
            states[voice] = model.get_state_for_audio_prompt(voice)
        torch.manual_seed(4213 + take)
        return model.generate_audio(states[voice], text).numpy(), model.sample_rate

    def plain(self, text):
        """The same words in a calm standard voice, to compare Pocket TTS with."""
        if self.language == "EN":
            audio, rate = self.kokoro(text, "bm_george", 1.0, 0)
        else:
            audio, rate = self.piper(text, ("de_DE-thorsten-medium", None), 1.0, 0)
        return trim(change_rate(np.asarray(audio, dtype=np.float64), rate, RATE))


# ---------- Sound ----------

def change_rate(audio, source, target):
    ratio = int(round(source)), int(target)
    divisor = np.gcd(*ratio)
    return resample_poly(audio, ratio[1] // divisor, ratio[0] // divisor)


def trim(audio, level=0.012, keep=0.05):
    loud = np.flatnonzero(np.abs(audio) > level * np.max(np.abs(audio)) / 0.5)
    pad = int(keep * RATE)
    return audio[max(0, loud[0] - pad):loud[-1] + pad]


def syllables(text):
    """German syllables: one for every group of vowels, two where two vowels meet that are no diphthong."""
    groups = re.findall(r"[aeiouyäöü]+", text.lower().replace("qu", "k"))
    return max(1, sum(1 if len(g) == 1 or g in ("ei", "ai", "au", "eu", "äu", "ie", "aa", "ee", "oo") else 2 for g in groups))


def tempo(audio, text):
    """Syllables per second of speech; silences of more than 0.15 s are not speech."""
    n = int(0.01 * RATE)
    loud = np.flatnonzero(np.array([np.max(np.abs(audio[i:i + n])) for i in range(0, len(audio) - n, n)]) > 0.04 * np.max(np.abs(audio)))
    gaps = np.diff(loud) - 1
    return syllables(text) / ((loud[-1] - loud[0] + 1 - gaps[gaps > 15].sum()) * 0.01)


def stretch(audio, factor):
    """Slower without a deeper voice (WSOLA): overlapping pieces are laid farther apart, each one where it fits the wave before it."""
    size, hop, search = int(0.04 * RATE), int(0.02 * RATE), int(0.012 * RATE)
    window = np.hanning(size + 1)[:size]
    padded = np.concatenate([np.zeros(search), audio, np.zeros(size + hop + 2 * search)])
    count = int(len(audio) * factor / hop)
    out, start = np.zeros(count * hop + size), search
    for i in range(count):
        if i > 0:
            goes_on = padded[start + hop:start + hop + size]   # what would follow if nothing were stretched
            middle = search + int(i * hop / factor)
            area = padded[middle - search:middle + search + size]
            if len(area) < size + 2 * search or len(goes_on) < size:
                break
            energy = np.sqrt(np.convolve(area ** 2, np.ones(size), "valid")) + 1e-6
            start = middle - search + int(np.argmax(np.correlate(area, goes_on, "valid") / energy))
        out[i * hop:i * hop + size] += padded[start:start + size] * window
    return out[:int(len(audio) * factor)]


def tighten(audio, longest=0.28):
    """The readers of long books rest between sentences; in a game the pauses are cut to `longest` seconds."""
    n = int(0.01 * RATE)
    frames = np.array([np.max(np.abs(audio[i:i + n])) for i in range(0, len(audio) - n, n)])
    quiet = frames < 0.03 * np.max(np.abs(audio))
    out, start, i = [], 0, 0
    while i < len(quiet):
        j = i
        while j < len(quiet) and quiet[j]:
            j += 1
        if (j - i) * n > longest * RATE:
            half = int(longest * RATE / 2)
            out.append(audio[start:i * n + half])
            start = j * n - half
        i = j + 1
    joined = out.pop(0) if out else np.zeros(0)
    fade = int(0.01 * RATE)
    ramp = np.linspace(0, 1, fade)
    for part in out + [audio[start:]]:   # soft joints, no clicks
        if len(joined):
            part = np.concatenate([joined[-fade:] * (1 - ramp) + part[:fade] * ramp, part[fade:]])
            joined = joined[:-fade]
        joined = np.concatenate([joined, part])
    return joined


def band(audio, low, high, order=2):
    return sosfilt(butter(order, [low, high], "bandpass", fs=RATE, output="sos"), audio)


def lowpass(audio, cut):
    return sosfilt(butter(2, cut, "lowpass", fs=RATE, output="sos"), audio)


def reverb(audio, seconds, wet, predelay=0.02, dark=4000):
    rng = np.random.default_rng(4213)
    n = int(seconds * RATE)
    tail = lowpass(rng.standard_normal(n), dark) * np.exp(-6.9 * np.arange(n) / n)
    tail = np.concatenate([np.zeros(int(predelay * RATE)), tail / np.sqrt(np.sum(tail ** 2))])
    padded = np.concatenate([audio, np.zeros(int(ECHO * RATE))])
    out = padded + wet * fftconvolve(padded, tail)[:len(padded)]
    fade = int(0.15 * RATE)
    out[-fade:] *= np.linspace(1, 0, fade)
    return out


def loudspeaker(audio):
    """Two tones, a click, a narrow horn that overdrives, and the echo from the walls of the courtyard."""
    t = np.arange(int(0.38 * RATE)) / RATE
    tones = [np.sin(2 * np.pi * f * t) * np.exp(-5 * t) * 0.35 for f in (659.3, 523.3)]
    chime = np.concatenate([tones[0][:int(0.26 * RATE)], tones[1]])
    signal = np.concatenate([chime, np.zeros(int(0.12 * RATE)), audio / np.max(np.abs(audio)), np.zeros(int(0.5 * RATE))])
    signal = np.tanh(2.6 * band(signal, 380, 3300))
    hiss = band(np.random.default_rng(1).standard_normal(len(signal)), 900, 3000) * 0.006
    out = signal + hiss
    for delay, gain in ((0.17, 0.32), (0.31, 0.16), (0.48, 0.07)):
        d = int(delay * RATE)
        out[d:] += lowpass(signal, 2200)[:-d] * gain
    return out


def radio(audio):
    """An old receiver: a narrow voice, a little overdriven, that fades and comes back. The crackle is a sound of its own
    (synth_radio.py), so that it goes on between the lines."""
    t = np.arange(len(audio)) / RATE
    signal = np.tanh(2.2 * band(audio / np.max(np.abs(audio)), 330, 3100, 3))
    signal *= 0.9 + 0.1 * np.sin(2 * np.pi * 0.37 * t + 1.0)
    return reverb(signal, 0.35, 0.05)


PLACES = {
    "radio": radio,
    "thought": lambda a: a,
    "near": lambda a: reverb(a, 0.5, 0.05),
    "hall": lambda a: reverb(a, 1.1, 0.16),
    "room": lambda a: reverb(lowpass(a, 3600), 0.6, 0.14),   # heard through a half-open door
    "memory": lambda a: reverb(a, 0.9, 0.12),
    "loudspeaker": loudspeaker,
}


def clear(audio):
    """A deep voice is hard to follow over music: less below 200 Hz, more of the consonants above 1500 Hz."""
    low, high = lowpass(audio, 200), sosfilt(butter(2, 1500, "highpass", fs=RATE, output="sos"), audio)
    return audio - 0.4 * low + 0.7 * high


def level(audio, rms_db=-20.0, peak_db=-1.5):
    """The same loudness for everybody, measured where somebody speaks; soft limit at the peak."""
    n = int(0.05 * RATE)
    frames = np.sqrt(np.array([np.mean(audio[i:i + n] ** 2) for i in range(0, len(audio) - n, n)]))
    speech = np.sqrt(np.mean(frames[frames > 0.15 * frames.max()] ** 2))
    audio = audio * 10 ** (rms_db / 20) / speech
    top = 10 ** (peak_db / 20)
    return top * np.tanh(audio / top)


# ---------- Is it the right text? ----------

def features(audio):
    n, hop = 600, 240
    window = np.hanning(n)
    spectrum = np.abs(np.fft.rfft(np.stack([audio[i:i + n] * window for i in range(0, len(audio) - n, hop)]))) ** 2
    mel = 700 * (10 ** (np.linspace(0, 2595 * np.log10(1 + 8000 / 700), 28) / 2595) - 1)
    freqs = np.fft.rfftfreq(n, 1 / RATE)
    bank = np.stack([np.interp(freqs, mel[i:i + 3], [0, 1, 0]) for i in range(26)])
    logs = np.log(spectrum @ bank.T + 1e-6)
    cepstrum = logs @ np.cos(np.pi * np.outer(np.arange(26) + 0.5, np.arange(1, 13)) / 26)
    return (cepstrum - cepstrum.mean(0)) / (cepstrum.std(0) + 1e-6)


def distance(a, b):
    """Dynamic time warping: how far two recordings are apart when the same sounds are laid over each other."""
    cost = np.sqrt(((a[:, None] - b[None]) ** 2).sum(-1))
    total = np.full((len(a) + 1, len(b) + 1), np.inf)
    total[0, 0] = 0
    for i in range(1, len(a) + 1):
        row, before = total[i], total[i - 1]
        best = np.minimum(before[1:], before[:-1])
        for j in range(1, len(b) + 1):
            row[j] = cost[i - 1, j - 1] + min(best[j - 1], row[j - 1])
    return total[-1, -1] / (len(a) + len(b))


def main():
    wanted = sys.argv[1:]
    language = wanted.pop(0) if wanted and wanted[0] in CASTS else "EN"
    cast = CASTS[language]
    lines, texts = read_lines(language)
    allowed = limits()
    voices = Voices(language)
    control = {}  # model Pocket only: the plain reading of the line before, as an example of a wrong text
    folder = os.path.join(PROJECT, "Audio", "Voice", "Lines", language)
    os.makedirs(folder, exist_ok=True)
    for key, text, who, place in lines:
        if wanted and not any(w in key for w in wanted):
            continue
        limit = allowed.get(key, 99.0)
        tail = 0.0 if place == "thought" else ECHO
        best, other = None, 0.0
        if cast[who][0] == "pocket":
            # This model invents its reading: three takes, the one closest to the plain reading of the same words wins.
            plain = features(voices.plain(text))
            wrong = control.get("last")
            control["last"] = plain
            for take in range(3):
                audio = tighten(voices.speak(text, who, take), 0.28 if language == "EN" else 0.35)
                far = distance(features(audio), plain)
                if best is None or far < best[0]:
                    best = (far, audio)
            if language in TEMPO:
                best = (best[0], stretch(best[1], min(1.4, max(1.0, tempo(best[1], text) / TEMPO[language]))))
            if wrong is not None:
                n = min(len(wrong), len(plain))
                other = distance(features(best[1])[:n], wrong[:n])
        else:
            audio = voices.calm(text, who)
            too_long = (len(audio) / RATE + tail) / limit
            if too_long > 1 and language not in TEMPO:   # there the film must wait instead: "TOO LONG" is printed
                audio = voices.speak(text, who, faster=min(1.2, too_long * 1.02))
            best = (0.0, audio)
        audio = PLACES[place](clear(best[1]) if place in ("thought", "radio") and language == "DE" else best[1])
        audio = level(audio, THOUGHTS[language] if place in ("thought", "radio") else -20.0)
        sf.write(os.path.join(folder, f"VO_{key}.wav"), audio, RATE, subtype="PCM_16")
        spoken = len(best[1]) / RATE
        mark = "  TOO LONG" if spoken + tail > limit else ""
        if other and best[0] > 0.85 * other:
            mark += "  LISTEN TO THIS ONE"
        print(f"{key:24s} {who:9s} {spoken:5.1f} s of {limit:4.1f}  match {best[0]:.2f} (wrong text {other:.2f})  {tempo(best[1], text):3.1f} syllables/s{mark}", flush=True)

    if language == "DE":
        guards = os.path.join(PROJECT, "Audio", "Voice", "Guards", "DE")
        os.makedirs(guards, exist_ok=True)
        for key in [k for k in texts if k.startswith("guard.") and (not wanted or any(w in k for w in wanted))]:
            for who in [w for w in cast if w.startswith("guard_")]:
                audio = level(voices.speak(SPOKEN["DE"].get(key, texts[key]), who), -18.0)
                sf.write(os.path.join(guards, f"VO_{key}_{who[6:]}.wav"), audio, RATE, subtype="PCM_16")
                print(f"{key:24s} {who:9s} {len(audio) / RATE:5.1f} s", flush=True)
    elif not wanted or "guard.wake" in wanted:
        for speaker in (95, 60, 76):
            audio = level(voices.speak(texts["guard.wake"], f"guard_{speaker}"), -18.0)
            sf.write(os.path.join(PROJECT, "Audio", "Voice", "Guards", f"VO_Wake_{speaker}.wav"), audio, RATE, subtype="PCM_16")
        print("guard.wake               3 voices")


if __name__ == "__main__":
    main()
