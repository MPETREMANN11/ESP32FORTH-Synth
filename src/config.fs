\ *************************************
\ config file for SYNTH project
\    Filename:      config.fs
\    Date:          26 nov 2026
\    Updated:       28 dec 2026
\    File Version:  1.0
\    MCU:           ESP32 all models
\    Forth:         ESP32forth all versions 7.x++
\    Copyright:     Marc PETREMANN
\    Author:        Marc PETREMANN
\    GNU General Public License
\ **************************************


RECORDFILE /spiffs/config.fs

\ non utilisé pour le moment
\ z" Livebox-1390L"       constant MY_WIFI_SSID
\ z" z4S3RuPgdopjekrNQC"  constant MY_WIFI_PASSWORD

oled
128 to WIDTH
 32 to HEIGHT
forth

defined? Wire.detect ESP32-S3? and [IF]
    08 to SDA_PIN
    09 to SCL_PIN
[THEN]

cr ." /spiffs/config.fs loaded"
<EOF>

