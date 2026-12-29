\ *************************************
\ main for ESP32 Synth
\    Filename:      main.fs
\    Date:          25 jan 2026
\    Updated:       29 jan 2026
\    File Version:  1.0
\    MCU:           ESP32-S3 - ESP32 WROOM
\    Forth:         ESP32forth all versions 7.0.7.21+
\    Copyright:     Marc PETREMANN
\    Author:        Marc PETREMANN
\    GNU General Public License
\ **************************************


RECORDFILE /spiffs/main.fs

DEFINED? --espsynth [if] forget --espsynth  [then]
create --espsynth

include /spiffs/config.fs


cr ." /spiffs/main.fs loaded "
<EOF>

