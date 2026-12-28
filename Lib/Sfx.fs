module PrototypeFighter.Scripts.Sfx

let Jump = "jump"
let Landing = [ "landing1"; "landing2" ]
let FootStep = [ "footstep1"; "footstep2"; "footstep3" ]
let Dash = "dash"
let Fireball = "throw_fireball"
let Clash = "projectile_clash"
let Blink = "blink"
let ActivateEX = "activate_ex"
let ActivateSuper = "activate_super"

let KnockDown = {|
    Soft = "knockdown"
    Hard = "knockdown_hard"
|}

let Hit = {|
    Light = "hit_light"
    Medium = "hit_medium"
    Heavy = "hit_heavy"
    Counter = "hit_counter"
    Armor = "amor_hit"
    ArmorBreak = "amor_break_hit"
    Parry = "parry_hit"
    Power = "hit_power"
|}

let Block = {|
    Light = "block_light"
    Medium = "block_medium"
    Heavy = "block_heavy"
|}

let Swing = {|
    LP = "swing_punch_light"
    MP = "swing_punch_medium"
    HP = "swing_punch_heavy"
    LK = "swing_kick_light"
    MK = "swing_kick_medium"
    HK = "swing_kick_heavy"
|}

let Throw = {|
    Connected = "throw_connected"
    Escape = "throw_escape"
|}
