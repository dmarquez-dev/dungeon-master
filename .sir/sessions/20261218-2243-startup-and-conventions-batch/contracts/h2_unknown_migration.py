"""Human check H2 of 20261218-2243-startup-and-conventions-batch.

Usage:
    python -I h2_unknown_migration.py add <database file>
        Prints the file's sha256, inserts the row 29991231000000_NotShipped into
        __EFMigrationsHistory, and prints the sha256 again (the baseline for the check).
    python -I h2_unknown_migration.py hash <database file>
        Prints the file's sha256 (run after the relaunch; it must equal the add's second line).
    python -I h2_unknown_migration.py remove <database file>
        Deletes that row again.
"""
import hashlib
import sqlite3
import sys

MIGRATION_ID = "29991231000000_NotShipped"


def sha256(path):
	with open(path, "rb") as handle:
		return hashlib.sha256(handle.read()).hexdigest()


def main():
	mode, path = sys.argv[1], sys.argv[2]
	if mode == "hash":
		print("SHA256", sha256(path))
		return
	print("BEFORE", sha256(path))
	connection = sqlite3.connect(path)
	try:
		if mode == "add":
			connection.execute(
				"INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion) VALUES (?, ?)",
				(MIGRATION_ID, "10.0.0"))
		elif mode == "remove":
			connection.execute(
				"DELETE FROM __EFMigrationsHistory WHERE MigrationId = ?",
				(MIGRATION_ID,))
		else:
			raise SystemExit("mode must be add, hash or remove")
		connection.commit()
		rows = [row[0] for row in connection.execute("SELECT MigrationId FROM __EFMigrationsHistory ORDER BY MigrationId")]
	finally:
		connection.close()
	print("HISTORY", " ".join(rows))
	print("AFTER", sha256(path))


if __name__ == "__main__":
	main()
