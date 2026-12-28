module PrototypeFighter.Scripts.Vfx

open FGScript

module HitSpark =
    let Small = "HitSpark.Normal.Small"
    let Medium = "HitSpark.Normal.Medium"
    let Large = "HitSpark.Normal.Large"
    let Special = "HitSpark.Normal.Special"
    let CounterSmall = "HitSpark.Counter.Small"
    let CounterMedium = "HitSpark.Counter.Medium"
    let CounterLarge = "HitSpark.Counter.Large"
    let CounterSpecial = "HitSpark.Counter.Special"
    let PunishSmall = "HitSpark.Punish.Small"
    let PunishMedium = "HitSpark.Punish.Medium"
    let PunishLarge = "HitSpark.Punish.Large"
    let PunishSpecial = "HitSpark.Punish.Special"
    let Block = "HitSpark.Block"
    let PunishCrumple = "HitSpark.Punish.Crumple"

module HitEffect =
    let Fire = "HitEffect.Fire"
    let Armor = "HitEffect.Armor"
    let ArmorBreak = "HitEffect.ArmorBreak"
    let Parry = "HitEffect.Parry"

module Fireball =
    let Hit = "Fireball.Hit"
    let Flash = "Fireball.Flash"
    let Super = "Fireball.Super"

module Auras =
    let EX = "ExFresnel"
    let Fire = "FireFresnel"
    let Armor = "WhiteFresnel"
    let White = "WhiteShader"

let Dust = "Dust"
let DarkScreen = "DarkScreen"
let WallHit = "WallHit"
let Blink = "Blink"
let ThrowEscape = "Throw.Escape"
let TrailPunch = "Trail.Punch"

let all = [
    def EFFECT HitSpark.Small { duration 16<frames> }
    def EFFECT HitSpark.Medium { duration 16<frames> }
    def EFFECT HitSpark.Large { duration 16<frames> }
    def EFFECT HitSpark.Special { duration 16<frames> }
    def EFFECT HitSpark.CounterSmall { duration 18<frames> }
    def EFFECT HitSpark.CounterMedium { duration 18<frames> }
    def EFFECT HitSpark.CounterLarge { duration 18<frames> }
    def EFFECT HitSpark.CounterSpecial { duration 18<frames> }
    def EFFECT HitSpark.PunishSmall { duration 30<frames> }
    def EFFECT HitSpark.PunishMedium { duration 30<frames> }
    def EFFECT HitSpark.PunishLarge { duration 30<frames> }
    def EFFECT HitSpark.PunishSpecial { duration 30<frames> }
    def EFFECT HitSpark.Block { duration 16<frames> }
    def EFFECT HitSpark.PunishCrumple { duration 30<frames> }

    def EFFECT HitEffect.Parry { duration 18<frames> }
    def EFFECT HitEffect.ArmorBreak { duration 25<frames> }
    def EFFECT HitEffect.Armor {
        duration 15<frames>
        aura Auras.Armor
    }

    def EFFECT HitEffect.Fire {
        duration 30<frames>
        aura Auras.Fire
        followTarget
    }

    def EFFECT ThrowEscape { duration 16<frames> }
    def EFFECT WallHit { duration 20<frames> }
    def EFFECT Dust { duration 25<frames> }

    def EFFECT Fireball.Hit { duration 20<frames> }
    def EFFECT Fireball.Flash { duration 30<frames> }

    def EFFECT TrailPunch {
        duration 12<frames>
        useTargetDisplay
    }

    def EFFECT Fireball.Super {
        duration 50<frames>
        ignoreFreeze
        followTarget
    }

    def EFFECT DarkScreen {
        duration 45<frames>
        ignoreFreeze
    }

    def EFFECT Blink {
        duration 15<frames>
        aura Auras.White 6<frames>
    }
]
