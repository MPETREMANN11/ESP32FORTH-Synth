\ *********************************************************************
\ synth.fs - synthetiseur ESP32-S3 + DAC PCM5100/5101/5102
\    Filename:      synth.fs
\    Date:          29 dec 2026
\    MCU:           ESP32-S3
\    Forth:         ESP32forth VSC v1.0.5 + userwords.h (moteur audio)
\ *********************************************************************


RECORDFILE /spiffs/synth.fs
only forth definitions
also internals

\ cree le vocabulaire synth si le noyau ne l'a pas deja fait
DEFINED? synth 0= [IF]
    vocabulary synth   synth definitions
    transfer synth-builtins
[THEN]

only forth
synth definitions

\ formes d'onde pour SYNTH.wave
DEFINED? WAVE_SINE 0= [IF]
    0 constant WAVE_SINE
    1 constant WAVE_TRIANGLE
    2 constant WAVE_SAW
    3 constant WAVE_SQUARE
[THEN]

\ --- Brochage -------------------------------------------------------
5 constant PIN_BCK      \ BCK du module DAC
6 constant PIN_LCK      \ LCK (LRCK, WS)
7 constant PIN_DIN      \ DIN
\ SCK du module DAC : a relier a GND

44100 constant SAMPLE_RATE

\ demarre le moteur audio
: synth-start ( -- )
    PIN_BCK PIN_LCK PIN_DIN SAMPLE_RATE SYNTH.begin
    dup if
        cr ." SYNTH.begin, erreur " .
    else
        drop
    then
  ;

\ --- Notes ----------------------------------------------------------
\ numero de note MIDI vers frequence : 69 = La 440 Hz
: midi>freq ( note -- ) ( F: -- hz )
    69 - s>f 12e f/  2e fswap f**  440e f*
  ;

: note-on ( note voix -- )
    swap midi>freq
    dup SYNTH.freq
    SYNTH.on
  ;

: note-off ( voix -- )
    SYNTH.off
  ;

\ coupe toutes les voix
: all-off ( -- )
    SYNTH.voices 0 do
        i SYNTH.off
    loop
  ;

\ --- Reglage commun a toutes les voix -------------------------------
: all-wave ( wave -- )
    SYNTH.voices 0 do
        dup i SYNTH.wave
    loop
    drop
  ;

: all-pan-center ( -- )
    SYNTH.voices 0 do
        0e i SYNTH.pan
    loop
  ;

\ --- Essais ---------------------------------------------------------
\ La 440 Hz a gauche, puis Mi 659 Hz a droite, puis les deux
: test-tone ( -- )
    WAVE_SINE 0 SYNTH.wave   -1e 0 SYNTH.pan   440e    0 SYNTH.freq
    WAVE_SINE 1 SYNTH.wave    1e 1 SYNTH.pan   659.26e 1 SYNTH.freq
    ." gauche "  0 SYNTH.on  1000 ms  0 SYNTH.off  500 ms
    ." droite "  1 SYNTH.on  1000 ms  1 SYNTH.off  500 ms
    ." les deux "  0 SYNTH.on 1 SYNTH.on  1000 ms  all-off  500 ms
    all-pan-center
  ;

\ les quatre formes d'onde sur un La 220 Hz
: test-waves ( -- )
    220e 0 SYNTH.freq
    4 0 do
        i 0 SYNTH.wave
        0 SYNTH.on  700 ms
        0 SYNTH.off 400 ms
    loop
  ;

\ accord de quatre notes : Do Mi Sol Si
: chord ( -- )
    WAVE_SAW all-wave
    60 0 note-on  64 1 note-on  67 2 note-on  71 3 note-on
    2000 ms
    all-off
  ;

create ARP-NOTES
    60 c, 64 c, 67 c, 71 c, 72 c, 71 c, 67 c, 64 c,

\ arpege, n fois ; les notes tournent sur 4 voix
: arpeggio ( n -- )
    WAVE_SQUARE all-wave
    0 do
        8 0 do
            ARP-NOTES i + c@  i 3 and note-on
            120 ms
            i 3 and note-off
        loop
    loop
  ;

\ charge de calcul du coeur audio
: .load ( -- )
    ." charge audio max : " SYNTH.load . ." % "
  ;

forth definitions

cr ." /sîffs/synth.fs loaded "
<EOF> 
