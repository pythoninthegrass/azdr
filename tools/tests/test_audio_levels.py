import shutil
import struct
import sys
import wave
from pathlib import Path

import pytest

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from audio_levels import clip_levels, main

pytestmark = pytest.mark.skipif(shutil.which("ffmpeg") is None, reason="needs ffmpeg")


def write_wav(path, samples, rate=22050):
    with wave.open(str(path), "wb") as out:
        out.setnchannels(1)
        out.setsampwidth(2)
        out.setframerate(rate)
        out.writeframes(b"".join(struct.pack("<h", int(s * 32767)) for s in samples))
    return path


def test_clip_levels_reports_duration_peak_and_rms(tmp_path):
    samples = [0.0] * 11025 + [0.5, -0.5] * 5512
    levels = clip_levels(write_wav(tmp_path / "tone.wav", samples))

    assert levels["duration"] == pytest.approx(1.0, abs=0.01)
    assert levels["peak"] == pytest.approx(0.5, abs=0.01)
    assert 0.2 < levels["rms"] < 0.5


def test_clip_levels_of_silence_is_zero(tmp_path):
    levels = clip_levels(write_wav(tmp_path / "quiet.wav", [0.0] * 2205))

    assert levels["peak"] == 0.0


def test_main_exits_nonzero_for_a_silent_clip_and_names_it(tmp_path, capsys):
    write_wav(tmp_path / "ok.wav", [0.0, 0.6] * 2205)
    write_wav(tmp_path / "quiet.wav", [0.0] * 4410)

    code = main([str(tmp_path / "ok.wav"), str(tmp_path / "quiet.wav")])

    out = capsys.readouterr().out
    assert code == 1
    assert "quiet.wav" in out and "SILENT" in out and "ok.wav" in out


def test_main_exits_zero_when_every_clip_has_signal(tmp_path):
    assert main([str(write_wav(tmp_path / "a.wav", [0.0, 0.6] * 2205))]) == 0
