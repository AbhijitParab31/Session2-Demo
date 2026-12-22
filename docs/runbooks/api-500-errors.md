# API returns 500 errors

Applies to: a business API that answers HTTP 500 for many callers. Treat as Critical.

## First 15 minutes
1. Check the API's health page and the last deployment time.
2. If a deployment happened in the last hour, roll it back using the release pipeline's Rollback stage.
3. Post an update in the incident channel every 30 minutes.

## Root cause
After service is restored, open a problem ticket and attach the logs from the failing period.
