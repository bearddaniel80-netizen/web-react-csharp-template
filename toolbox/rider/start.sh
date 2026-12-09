#!/bin/bash
Xvfb :1 -screen 0 "$RESOLUTION" &
sleep 1
dbus-launch --exit-with-session openbox &
x11vnc -display :1 -forever -shared -nopw -rfbport 5900 -quiet &
websockify --web /usr/share/novnc 6080 localhost:5900 &
exec /opt/rider/bin/rider.sh