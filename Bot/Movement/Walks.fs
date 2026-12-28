module PrototypeFighter.Scripts.Bot.Movement.WalkStates

open FGScript
open PrototypeFighter.Scripts
open PrototypeFighter.Scripts.Bot

let all =
    def PARTIAL {
        def STATE s.Walk.F {
            stance Stand
            category Movement
            validateNeutral

            trigger {
                command F
                lenience 0<frames>
                skipRelease
            }

            transitions {
                t.allAttacks
                t.allJumps
                t.allDashes
                t.regularThrows
                s.Cr.Neutral
                s.Walk.B
            }

            action {
                On ActionBegin { clear Friction }
                On ActionEnd { clear Vel.X }

                On EachFrame {
                    gain r.Stamina p.StaminaRecovery.Fast
                    Unless(Query.input F) { exit }
                }

                // the first frame has 25% of the horizontal speed
                set Vel.X (25 %= p.WalkSpeed)

                Timer 1<frames> {
                    boundState
                    set Vel.X p.WalkSpeed
                }

                If(Query.LastCategory(Guard, Blockstun)) {
                    animate Blend (a.St.Guard, 34) a.Walk.F 10
                    goto "walk"
                }

                If(Query.LastState s.WakeUp.FaceUp) {
                    animate Blend (a.WakeUp.FaceUp, 31) a.Walk.F 10
                    goto "walk"
                }

                If(Query.LastState s.WakeUp.FaceDown) {
                    animate Blend (a.WakeUp.FaceDown, 31) a.Walk.F 10
                    goto "walk"
                }

                animate Blend a.St.Idle a.Walk.F 10

                label "walk"
                animate a.Walk.F 1 17
                playSound Sfx.FootStep
                animate a.Walk.F 18 46
                playSound Sfx.FootStep
                animate a.Walk.F 47 61

                Loop {
                    animate a.Walk.F 0 17
                    playSound Sfx.FootStep
                    animate a.Walk.F 18 46
                    playSound Sfx.FootStep
                    animate a.Walk.F 47 61
                }
            }
        }

        def STATE s.Walk.B {
            stance Stand
            category Movement
            allow Meta.Guard.All
            validateNeutral

            trigger {
                command B
                lenience 0<frames>
                skipRelease
            }

            transitions {
                t.allAttacks
                t.allJumps
                t.allDashes
                t.regularThrows
                s.Cr.Neutral
                s.Walk.F
            // except s.St.HK // just for testing
            }

            action {
                On ActionBegin { clear Friction }
                On ActionEnd { clear Vel.X }

                On EachFrame {
                    gain r.Stamina p.StaminaRecovery.Slow
                    Unless(Query.input B) { exit }
                }

                // the first frame has 25% of the horizontal speed
                set Vel.X (25 %= p.BackWalkSpeed)

                Timer 1<frames> {
                    boundState
                    set Vel.X p.BackWalkSpeed
                }

                If(Query.LastCategory(Guard, Blockstun)) {
                    animate Blend (a.St.Guard, 34) a.Walk.B 10
                    goto "walk"
                }

                If(Query.LastState s.WakeUp.FaceUp) {
                    animate Blend (a.WakeUp.FaceUp, 31) a.Walk.B 10
                    goto "walk"
                }

                If(Query.LastState s.WakeUp.FaceDown) {
                    animate Blend (a.WakeUp.FaceDown, 31) a.Walk.B 10
                    goto "walk"
                }

                animate Blend a.St.Idle a.Walk.B 10

                label "walk"
                animate a.Walk.B 1 19
                playSound Sfx.FootStep
                animate a.Walk.B 20 37
                playSound Sfx.FootStep (Volume -8<Db>)

                Loop {
                    animate a.Walk.B 0 19
                    playSound Sfx.FootStep
                    animate a.Walk.B 20 37
                    playSound Sfx.FootStep (Volume -8<Db>)
                }
            }
        }
    }
