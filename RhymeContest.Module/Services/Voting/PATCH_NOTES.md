
VOTE SYSTEM V3 PATCH

CHANGES:
- Introduced Reddit-style weighted voting
- Added reputation-based vote influence
- Added fraud detection (fingerprint + rate)
- Added idempotency key to prevent duplicate votes
- Enforced strict server-side self-vote blocking
- Supports hidden voting mode per contest
- Clean separation of services

DB ADDITIONS REQUIRED:
- Votes.Weight (int)
- Votes.IdempotencyKey (string, unique index)
- Votes.CreatedAt (datetime)

OPTIONAL:
- Add index on EntryId
- Add index on UserId + EntryId
