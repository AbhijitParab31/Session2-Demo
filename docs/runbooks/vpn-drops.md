# VPN drops every hour

Applies to: home workers whose VPN disconnects about once an hour.

## Cause
The VPN app renews its session every 60 minutes. Old app versions fail the renewal and drop.

## Fix
1. Check the VPN app version under Help > About. Anything older than 5.2 has the problem.
2. Update the app from the software portal.
3. Restart the laptop and reconnect with the 'Office' profile.

## If it still drops
Collect the log (Help > Export log) and attach it to the ticket. Escalate to the network team.
