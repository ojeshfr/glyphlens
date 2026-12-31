"""Exact model manifest field validation, without model or archive downloads."""
from __future__ import annotations

import json
import unittest
from glyphlens_worker.models.manifest import Manifest, ManifestError, PACKAGE_VERSION_PATTERN


class ManifestFieldTests(unittest.TestCase):
    def setUp(self) -> None:
        self.manifest = Manifest("en", "zh", "English", "Chinese", "1.0", "", "a" * 64, 123,
                                 "b" * 64, 45, "2026-12-31T00:00:00Z")

    def test_valid_manifest_roundtrip(self) -> None:
        self.assertEqual(Manifest.from_json(self.manifest.to_json()), self.manifest)

    def test_exact_pattern_fields_reject_trailing_newline(self) -> None:
        for key, value in (("from", "en\n"), ("packageVersion", "1.0\n"),
                           ("archiveSha256", "a" * 64 + "\n"), ("modelSha256", "b" * 64 + "\n")):
            with self.subTest(key=key):
                data = json.loads(self.manifest.to_json())
                data[key] = value
                with self.assertRaises(ManifestError):
                    Manifest.from_json(json.dumps(data).encode())

    def test_schema_must_be_integer_not_bool_or_float(self) -> None:
        for value in (True, 1.0, "1", 2, None):
            with self.subTest(value=value):
                data = json.loads(self.manifest.to_json())
                data["schema"] = value
                with self.assertRaises(ManifestError):
                    Manifest.from_json(json.dumps(data).encode())

    def test_shared_importer_version_pattern_is_exact(self) -> None:
        self.assertIsNone(PACKAGE_VERSION_PATTERN.match("1.0\n"))
        self.assertIsNotNone(PACKAGE_VERSION_PATTERN.match("1.0"))
