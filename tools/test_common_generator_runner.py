"""Regression controls for immutable cross-pack snapshots."""
from pathlib import Path
import subprocess
import tempfile
import unittest

from test_common_generator import snapshot


class SnapshotChecks(unittest.TestCase):
    def test_snapshot_ignores_mutable_checkout_and_records_exact_commit(self):
        with tempfile.TemporaryDirectory() as temporary:
            root = Path(temporary) / 'repo'
            stage = Path(temporary) / 'stage'
            root.mkdir()
            def git(*args):
                return subprocess.run(['git', '-C', str(root), *args], check=True, capture_output=True, timeout=30).stdout
            git('init', '-q')
            path = root / 'Generator.cs'
            path.write_bytes(b'pinned source')
            git('add', '.')
            git('-c', 'user.name=Fixture', '-c', 'user.email=fixture@example.invalid', 'commit', '-qm', 'fixture')
            sha = git('rev-parse', 'HEAD').decode().strip()
            path.write_bytes(b'different uncommitted source')
            target, actual = snapshot(root, sha, 'Generator.cs', stage)
            self.assertEqual(sha, actual)
            self.assertEqual(b'pinned source', target.read_bytes())
            with self.assertRaises(ValueError):
                snapshot(root, '', 'Generator.cs', stage)
            with self.assertRaises(subprocess.CalledProcessError):
                snapshot(root, sha, 'Missing.cs', stage)


if __name__ == '__main__':
    unittest.main()
