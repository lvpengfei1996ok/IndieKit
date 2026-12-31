import json
from pathlib import Path
import struct
import tempfile
import unittest
import wave

import voice


class VoiceTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        self.rows = voice.sheet(Path(__file__).with_name("lines.json"))
        self.row = self.rows[0] | {"reviewed": True, "file": "test.wav"}

    def write(self, samples, rate=24000):
        with wave.open(str(self.root / "test.wav"), "wb") as f:
            f.setparams((1, 2, rate, 0, "NONE", "PCM"))
            f.writeframes(struct.pack(f"<{len(samples)}h", *samples))

    def test_partial_window_and_final_close(self):
        self.write([0] * 600 + [4096] * 53)
        result = voice.build([self.row], self.root)[0]
        self.assertEqual(result["samples"], 653)
        self.assertEqual(result["mouth"], [0, 164, 0])
        self.assertEqual(result["subtitle"], self.row["subtitle"])
        self.assertNotIn("reading", result)
        self.assertNotIn("take", result)

    def test_missing_and_unreviewed(self):
        with self.assertRaises(ValueError):
            voice.build(self.rows, self.root)
        with self.assertRaises(FileNotFoundError):
            voice.build([self.row], self.root)

    def test_invalid_rows(self):
        for patch in ({}, {"take": 0}, {"file": "../bad.wav"}, {"mode": "typo"}):
            path = self.root / "bad.json"
            path.write_text(json.dumps([self.row, self.row | {"line":"other"} | patch]
                                       if patch else [self.row, self.row]))
            with self.assertRaises(ValueError):
                voice.sheet(path)

    def test_audio_errors(self):
        for samples, rate in (([32767], 24000), ([0]*600, 24000), ([4000], 44100)):
            self.write(samples, rate)
            with self.assertRaises(ValueError):
                voice.build([self.row], self.root)

    def test_truncated_recording(self):
        self.write([2048]*601)
        f = self.root / "test.wav"
        f.write_bytes(f.read_bytes()[:-2])
        with self.assertRaises(ValueError):
            voice.build([self.row], self.root)


if __name__ == "__main__":
    unittest.main()
