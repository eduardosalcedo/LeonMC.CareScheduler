#!/bin/bash
# Double-click this file in Finder to start both servers and open the app.
# First run: macOS may block it as "unidentified developer" -- right-click (or
# Control-click) the file, choose Open, then confirm. After that, double-click works.

DIR="$(cd "$(dirname "$0")" && pwd)"
API_DIR="$DIR/src/Api"
UI_DIR="$DIR/src/ClientApp"

echo "Starting the API and frontend in their own Terminal windows..."

osascript <<EOF
tell application "Terminal"
    activate
    do script "cd '$API_DIR' && echo 'Starting API on https://localhost:5001 ...' && dotnet run"
    do script "cd '$UI_DIR' && echo 'Starting Angular dev server on http://localhost:4200 ...' && npm start"
end tell
EOF

echo "Waiting for the frontend to become available (this can take 20-60 seconds the first time)..."
for i in $(seq 1 90); do
  if curl -s -o /dev/null http://localhost:4200; then
    echo "Frontend is up. Opening browser..."
    open http://localhost:4200
    exit 0
  fi
  sleep 1
done

echo "Timed out waiting for http://localhost:4200. Check the two Terminal windows that opened for errors."
