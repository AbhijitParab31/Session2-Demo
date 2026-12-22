# Server disk full

Applies to: build servers and file servers that report low disk space.

## Fix
1. Sign in to the server and check which folder is largest.
2. On build servers, clear the build cache folder and old artefacts older than 14 days.
3. Confirm at least 20% free space, then resolve the ticket.

## Prevent it
Ask the platform team to add a disk alert at 80%.
