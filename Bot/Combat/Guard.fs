module PrototypeFighter.Scripts.Bot.GuardStates

open FGScript
open PrototypeFighter.Scripts
open Macros

let all =
    def PARTIAL {
        def STATE s.St.BlockStun {
            stance Stand
            category Blockstun
            updateDuringFrameStop

            trigger {
                command B
                lenience 0<frames>
                skipRelease
            }

            transitions { after 3<frames> s.System.PushBlock }

            let total = Var.Entity.stunFrames + Var.stopFrames

            let deg =
                switch (
                    Args.BlockStun.intensity,
                    [
                        Intensity.Light => -12
                        Intensity.Medium => -20
                        Intensity.Heavy => -30
                        Intensity.Unique => -30
                    ],
                    defaultValue = -10
                )

            action { animateBend total a.St.Guard 33 bones.Spine deg }
        }

        def STATE s.Cr.BlockStun {
            stance Crouch
            category Blockstun
            updateDuringFrameStop

            trigger {
                command DB
                lenience 0<frames>
                skipRelease
            }

            transitions { after 3<frames> s.System.PushBlock }

            let deg = var ()
            let total = var ()

            action {
                set total (Var.Entity.stunFrames + Var.stopFrames)

                set
                    deg
                    (switch (
                        Args.BlockStun.intensity,
                        [
                            Intensity.Light => -12
                            Intensity.Medium => -20
                            Intensity.Heavy => -30
                            Intensity.Unique => -30
                        ],
                        defaultValue = -10
                    ))

                animateBend total a.Cr.Guard 33 bones.Spine deg
            }
        }

        def STATE s.St.Guard {
            stance Stand
            category Guard

            trigger {
                command B
                skipRelease
            }

            transitions {
                t.allJumps
                t.regularThrows
                t.allAttacks
                t.allTaunts
            }

            action {
                On EachFrame { If !(Var.Entity.inProximityGuard .& (Query.input B)) { exit } }
                animate a.St.Guard 1 11
                Loop { animate a.St.Guard 12 33 }
            }
        }

        def STATE s.Cr.Guard {
            stance Crouch
            category Guard

            trigger {
                command DB
                skipRelease
            }

            transitions {
                t.allJumps
                t.regularThrows
                t.allAttacks
                t.allTaunts
            }

            action {
                On EachFrame { If(!(Var.Entity.inProximityGuard .& (Query.input DB))) { exit } }
                animate a.Cr.Guard 1 11
                Loop { animate a.Cr.Guard 12 33 }
            }
        }
    }
