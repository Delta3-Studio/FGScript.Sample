module PrototypeFighter.Scripts.Stun

open FGScript

let Level = [
    {
        HitStun = 0
        BlockStun = 0
        HitStop = 0
    }
    {
        HitStun = 15
        BlockStun = 10
        HitStop = 9
    }
    {
        HitStun = 17
        BlockStun = 12
        HitStop = 10
    }
    {
        HitStun = 19
        BlockStun = 14
        HitStop = 11
    }
    {
        HitStun = 21
        BlockStun = 17
        HitStop = 12
    }
    {
        HitStun = 23
        BlockStun = 19
        HitStop = 13
    }
    {
        HitStun = 25
        BlockStun = 21
        HitStop = 14
    }
    {
        HitStun = 27
        BlockStun = 23
        HitStop = 15
    }
]

let Light = Level[1]
let Medium = Level[3]
let Heavy = Level[5]
let MaxLevel = Level[7]
