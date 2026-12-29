RECORDFILE /spiffs/autoexec.fs

\ élargit la zone affichable pour VLIST
internals 140 to line-width forth

oled
128 to WIDTH
 32 to HEIGHT
forth
oled oledInit forth

<EOF>
