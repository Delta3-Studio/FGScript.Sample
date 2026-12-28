module PrototypeFighter.Scripts.Bot.Specials.UppercutStates

open FGScript
open PrototypeFighter.Scripts
open PrototypeFighter.Scripts.Bot

let all =
    def PARTIAL {
        let UppercutGravity = 0.82

        def STATE s.Sp.Uppercut.L {
            stance Stand
            category Special

            trigger { command DP LP }

            attack {
                light
                punch
                damage 85
                gain r.Energy 40
                hitSound Sfx.Hit.Heavy
                set Stun.Level[4]
                set KnockUp (3, 10) p.FallGravity
                set JuggleLimit (p.JL.Specials * 2)
                set Air KnockBack OnHit (3, 9) p.FallGravity
                set Air KnockUp (On(CounterHit, Punish)) (0.6, 13.0) p.KnockGravity
            }

            action {
                On ActionEnd {
                    clear Vel
                    clear Acc
                }

                phase Startup
                frame a.Sp.Uppercut 0

                effect Vfx.TrailPunch {
                    Target.Self
                    At.RightHand
                }

                frame a.Sp.Uppercut 1
                frame a.Sp.Uppercut 3
                frame a.Sp.Uppercut 5
                playVoice v.Sp.Uppercut (Pitch 2<percent>)

                phase Active
                set Vel.X 3
                playSound Sfx.Swing.MP
                animate a.Sp.Uppercut 6 8

                stance Airborne
                set Gravity UppercutGravity
                set Vel.Y 11

                effect Vfx.Dust { transform (Rotate(Axis.Z, -105.<deg>)) (Scale(Axis.XYZ, 1.5)) }

                animate a.Sp.Uppercut 9 14
                set Friction 0.3
                frame a.Sp.Uppercut 15

                phase Recovery
                Repeat(Var.Body.currentApexFrames - 1) { frame a.Sp.Uppercut 19 }
                animate a.Sp.Uppercut 20 25
                clear Vel.X
                clear Friction
                On Landing { goto "landing" }
                animate a.Sp.Uppercut 26 50

                label "landing"
                stance Default
                call "LandEffect"
                animate a.Sp.Uppercut 51 62
            }
        }

        def STATE s.Sp.Uppercut.M {
            stance Stand
            category Special

            trigger { command DP MP }

            attack {
                medium
                punch
                damage 100
                gain r.Energy 40
                hitSound Sfx.Hit.Heavy
                set Stun.Level[5]
                set JuggleLimit p.JL.Specials
                set KnockUp (3, 12) p.FallGravity
                set Air KnockBack (3, 11) p.FallGravity
            }

            transitions { t.airDashCancellable }

            action {
                On ActionEnd {
                    clear Vel
                    clear Acc
                }

                phase Startup
                animate a.Sp.Uppercut 0 1
                set Vel.X 6

                effect Vfx.TrailPunch {
                    Target.Self
                    At.RightHand
                }

                animate a.Sp.Uppercut 2 3
                playVoice v.Sp.Uppercut (Pitch 2<percent>)
                frame a.Sp.Uppercut 5

                phase Active
                set Vel.X 4.2
                playSound Sfx.Swing.HP
                animate a.Sp.Uppercut 6 8

                stance Airborne
                set Gravity UppercutGravity
                set Vel.Y 12.5
                effect Vfx.Dust { transform (Rotate(Axis.Z, -105.<deg>)) (Scale(Axis.XYZ, 1.5)) }
                animate a.Sp.Uppercut 9 14
                set Friction 0.3
                frame a.Sp.Uppercut 15

                phase Recovery
                Repeat(Var.Body.currentApexFrames - 1) { frame a.Sp.Uppercut 19 }
                animate a.Sp.Uppercut 20 25
                clear Vel.X
                clear Friction
                On Landing { goto "landing" }
                animate a.Sp.Uppercut 26 50

                label "landing"
                stance Default
                call "LandEffect"
                animate a.Sp.Uppercut 51 62
            }
        }

        def STATE s.Sp.Uppercut.H {
            stance Stand
            category Special

            trigger { command DP HP }

            transitions {
                t.specialDashCancellable
                chain t.allSupers
            }

            attack {
                heavy
                punch
                damage 120
                gain r.Energy 40
                hitSound Sfx.Hit.Heavy
                set Stun.Level[6]
                set JuggleLimit p.JL.Specials
                set KnockUp (3.6, 14.0) p.FallGravity
                set Air KnockBack (3.6, 13.0) p.FallGravity
                extra HitStop 4<frames>
            }

            action {
                On ActionEnd {
                    clear Vel
                    clear Acc
                }

                phase Startup
                animate a.Sp.Uppercut 0 1
                set Vel.X 8

                effect Vfx.TrailPunch {
                    Target.Self
                    At.RightHand
                }

                animate a.Sp.Uppercut 2 3

                playVoice v.Sp.Uppercut (Pitch 2<percent>)
                set Vel.X 10
                animate a.Sp.Uppercut 4 5

                phase Active
                set Vel.X 4
                playSound Sfx.Swing.HP
                animate a.Sp.Uppercut 6 8

                stance Airborne
                set Gravity UppercutGravity
                set Vel.Y 16
                effect Vfx.Dust { transform (Rotate(Axis.Z, -105.<deg>)) (Scale(Axis.XYZ, 1.5)) }
                animate a.Sp.Uppercut 9 14
                set Friction 0.3
                frame a.Sp.Uppercut 15

                phase Recovery
                Repeat(Var.Body.currentApexFrames - 1) { frame a.Sp.Uppercut 19 }
                animate a.Sp.Uppercut 20 25
                clear Vel.X
                clear Friction
                On Landing { goto "landing" }
                animate a.Sp.Uppercut 26 50

                label "landing"
                stance Default
                call "LandEffect"
                animate a.Sp.Uppercut 51 62
            }
        }

        def STATE s.Sp.Uppercut.EX {
            stance Stand
            category Special
            priority 1
            cost r.Energy 100

            trigger { command DP PP }

            transitions {
                t.specialDashCancellable
                chain t.allSupers

                chainTo s.Sp.DiveKick.EX {
                    cancelWindow 45<frames>
                    lenience 12<frames>
                    after 20<frames>
                    before 48<frames>
                    skip 5<frames>
                    cost r.Stamina 200
                    call "SpecialCancelBlink"
                }
            }

            attack {
                punch
                unique
                damage 70
                gain r.Energy 20
                hitSound Sfx.Hit.Heavy
                set Stun.Level[6]
                set KnockUp (3.5, 14.0) p.FallGravity
                set Air KnockBack (3.5, 14.0) p.FallGravity
                extra HitStop 6<frames>
            }

            action {
                On ActionBegin {
                    aura Vfx.Auras.EX
                    playSound Sfx.ActivateEX
                    enable FullyInvuln
                }

                On ActionEnd {
                    clear Vel
                    clear Acc
                    disable FullyInvuln
                }

                phase Startup
                frame a.Sp.Uppercut 0
                frame a.Sp.Uppercut 1

                effect Vfx.TrailPunch {
                    Target.Self
                    At.RightHand
                }

                set Vel.X 10
                frame a.Sp.Uppercut 3
                frame a.Sp.Uppercut 5
                playVoice v.Sp.Uppercut (Pitch 2<percent>)

                phase Active
                set Vel.X 5.8
                playSound Sfx.Swing.HP
                animate a.Sp.Uppercut 6 8

                stance Airborne
                set Gravity UppercutGravity
                set Vel.Y 16
                effect Vfx.Dust { transform (Rotate(Axis.Z, -105.<deg>)) (Scale(Axis.XYZ, 1.5)) }
                animate a.Sp.Uppercut 9 10
                hitAgain
                animate a.Sp.Uppercut 11 14
                set Friction 0.3
                frame a.Sp.Uppercut 15 6<times>

                phase Recovery
                disable FullyInvuln
                Repeat(Var.Body.currentApexFrames - 1) { frame a.Sp.Uppercut 19 }
                animate a.Sp.Uppercut 20 25
                clear Vel.X
                clear Friction
                On Landing { goto "landing" }
                animate a.Sp.Uppercut 26 50

                label "landing"
                stance Default
                clearAura Vfx.Auras.EX
                call "LandEffect"
                animate a.Sp.Uppercut 51 62
            }
        }
    }
