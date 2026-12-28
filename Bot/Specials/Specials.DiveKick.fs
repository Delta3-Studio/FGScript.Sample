module PrototypeFighter.Scripts.Bot.Specials.DiveKickStates

open FGScript
open PrototypeFighter.Scripts
open PrototypeFighter.Scripts.Bot
open PrototypeFighter.Scripts.Macros

let all =
    def PARTIAL {
        def STATE s.Sp.DiveKick.L {
            stance Airborne
            category Special

            require Airborne
            condition (var Pos.Y .>= 50)

            trigger {
                command QCB LK
                motionLenience 16<frames>
            }

            transitions { t.airDashCancellable }

            attack {
                light
                kick
                hitSound Sfx.Hit.Medium
                damage 60
                gain r.Energy 20
                set HitStun 24<frames>
                set BlockStun 15<frames>
                set HitStop 13<frames>
                set JuggleLimit p.JL.Specials
                set HitFlags.SpikeDown
            }

            defaultArgs (args 5)

            action {
                On ActionBegin {
                    stop
                    force Air KnockUp (3, 8) p.KnockGravity
                }

                phase Startup
                frame a.Sp.DiveKick 0
                playVoice v.Attack.Medium
                animate a.Sp.DiveKick 1 15

                phase Active
                On Landing { goto "landed" }
                On ActionEnd { clear Vel }
                playSound Sfx.Swing.MK
                set Vel.X Arg1
                set Vel.Y -14
                frame a.Sp.DiveKick 16

                Repeat(Var.Body.currentFallFrames - 3) { frame }
                attackExtra HitStun 3<frames>
                On(DidHit, GotBlocked) { screenShake 14<frames> 6.5 }
                Loop { frame }

                label "landed"
                clearEvent Landing
                stance Stand
                clear Vel

                phase Recovery
                frame a.Sp.DiveKickLanding 0
                playSound Sfx.Landing
                call "LandEffect"
                fitAnimate (num 17) a.Sp.DiveKickLanding 1 23
            }
        }

        def STATE s.Sp.DiveKick.M {
            stance Airborne
            category Special

            require Airborne
            condition (var Pos.Y .>= 50)

            trigger {
                command QCB MK
                motionLenience 16<frames>
            }

            transitions { t.airDashCancellable }

            attack {
                medium
                kick
                hitSound Sfx.Hit.Medium
                damage 60
                gain r.Energy 20
                set HitStun 24<frames>
                set BlockStun 15<frames>
                set HitStop 13<frames>
                set JuggleLimit p.JL.Specials
                set HitFlags.SpikeDown
            }

            defaultArgs (args 10)
            useAction s.Sp.DiveKick.L
        }

        def STATE s.Sp.DiveKick.H {
            stance Airborne
            category Special

            require Airborne
            condition (var Pos.Y .>= 50)

            trigger {
                command QCB HK
                motionLenience 16<frames>
            }

            transitions { t.airDashCancellable }

            attack {
                heavy
                kick
                hitSound Sfx.Hit.Medium
                damage 60
                gain r.Energy 20
                set HitStun 24<frames>
                set BlockStun 15<frames>
                set HitStop 13<frames>
                set JuggleLimit p.JL.Specials
                set HitFlags.SpikeDown
            }

            defaultArgs (args 15)
            useAction s.Sp.DiveKick.L
        }

        def STATE s.Sp.DiveKick.EX {
            stance Airborne
            category Special

            require Airborne
            condition (var Pos.Y .>= 50)
            cost r.Energy 100

            transitions { t.airDashCancellable }

            trigger {
                command QCB KK
                motionLenience 16<frames>
            }

            attack {
                unique
                kick
                hitSound Sfx.Hit.Heavy
                damage 80
                gain r.Energy 10
                set HitStun 26<frames>
                set BlockStun 18<frames>
                set HitStop 13<frames>
                set JuggleLimit p.JL.ExSpecials
                set HitFlags.SpikeDown HitFlags.GroundBounce
            }

            action {
                On ActionBegin {
                    stop
                    force Air KnockUp (3, 8) p.KnockGravity
                    aura Vfx.Auras.EX
                    playSound Sfx.ActivateEX
                }

                phase Startup
                frame a.Sp.DiveKick 0
                playVoice v.Attack.Medium
                animate a.Sp.DiveKick 3 15

                phase Active
                On Landing { goto "landed" }
                On ActionEnd { clear Vel }
                playSound Sfx.Swing.MK
                set Vel (12, -14)
                frame a.Sp.DiveKick 16

                Repeat(Var.Body.currentFallFrames - 3) { frame }
                attackExtra HitStun 4<frames>
                On(DidHit, GotBlocked) { screenShake 14<frames> 6.5 }
                Loop { frame }

                label "landed"
                clearEvent Landing
                stance Stand
                clear Vel

                phase Recovery
                frame a.Sp.DiveKickLanding 0
                clearAura Vfx.Auras.EX
                playSound Sfx.Landing
                call "LandEffect"
                fitAnimate (num 11) a.Sp.DiveKickLanding 1 23
            }
        }
    }
