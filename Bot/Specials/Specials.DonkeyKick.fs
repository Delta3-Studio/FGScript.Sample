module PrototypeFighter.Scripts.Bot.Specials.DonkeyKickStates

open FGScript
open PrototypeFighter.Scripts
open PrototypeFighter.Scripts.Bot

let all =
    def PARTIAL {
        def STATE s.Sp.DonkeyKick.L {
            stance Stand
            category Special
            require Grounded

            trigger { command (C.B' Speed.Fast) F LK }

            transitions {
                chain t.allSupers
                t.specialDashCancellable
            }

            attack {
                light
                kick
                hitSound Sfx.Hit.Heavy
                damage 100
                damage r.Stamina 15 OnBlock
                gain r.Energy 30
                set Stun.MaxLevel
                set JuggleLimit p.JL.Specials
                set KnockBack (5.0, 8.5) p.FallGravity
            }

            action {
                On ActionEnd {
                    clear Vel.X
                    clear Acc.X
                }

                On DidHit {
                    set Friction 2
                    screenShake 12<frames> (6, 8)
                }

                phase Startup
                animate a.Sp.DonkeyKick 14 18
                playVoice v.Attack.Heavy
                animate a.Sp.DonkeyKick 19 24
                playSound Sfx.Swing.HK
                animate a.Sp.DonkeyKick 25 26

                phase Active

                effect Vfx.Dust {
                    At.Foot
                    transform (Scale(Axis.XY, 1.25))
                }

                set Vel.X 19
                set Friction 1
                animate a.Sp.DonkeyKick 27 32

                phase Recovery
                disable HitBox ProximityBox
                clear Vel.X
                animate a.Sp.DonkeyKick 34 55
                frame a.Sp.DonkeyKick 65
            }
        }

        def STATE s.Sp.DonkeyKick.M {
            stance Stand
            category Special
            require Grounded

            trigger { command !B F MK }

            transitions {
                chain t.allSupers
                t.specialDashCancellable
            }

            attack {
                medium
                kick
                hitSound Sfx.Hit.Heavy
                damage 110
                damage r.Stamina 20 OnBlock
                gain r.Energy 40
                set Stun.MaxLevel
                set JuggleLimit p.JL.Specials
                set BlockStun 15<frames>
                set KnockBack (6, 9) p.FallGravity
            }

            action {
                On ActionEnd {
                    clear Vel.X
                    clear Acc.X
                }

                On DidHit {
                    set Friction 2
                    screenShake 20<frames> (6, 8)
                }

                phase Startup
                animate a.Sp.DonkeyKick 10 14
                playVoice v.Attack.Heavy
                animate a.Sp.DonkeyKick 15 20
                playSound Sfx.Swing.HK
                animate a.Sp.DonkeyKick 21 26

                phase Active

                effect Vfx.Dust {
                    At.Foot
                    transform (Scale(Axis.XY, 1.25))
                }

                set Vel.X 21
                set Friction 1.2
                animate a.Sp.DonkeyKick 27 36

                phase Recovery
                clear Vel.X
                animate a.Sp.DonkeyKick 38 56
                animate a.Sp.DonkeyKick 62 65
            }
        }

        def STATE s.Sp.DonkeyKick.H {
            stance Stand
            category Special
            require Grounded

            trigger { command !B F HK }

            transitions {
                chain t.allSupers
                t.specialDashCancellable
            }

            attack {
                heavy
                kick
                hitSound Sfx.Hit.Heavy
                damage 130
                damage r.Stamina 30 OnBlock
                gain r.Energy 45
                set Stun.MaxLevel
                set JuggleLimit p.JL.Specials
                set JuggleIncrease 2
                set BlockStun 16<frames>
                set KnockBack (7, 10) p.FallGravity
                set HitFlags.WallSplat
                set KnockBack (On(Punish)) (10, 12) p.FallGravity
            }

            action {
                On ActionEnd {
                    clear Vel.X
                    clear Acc.X
                }

                On DidHit {
                    set Friction 2.4
                    screenShake 20<frames> (6, 8)
                }

                phase Startup
                animate a.Sp.DonkeyKick 0 5
                playVoice v.Attack.Heavy
                animate a.Sp.DonkeyKick 6 20
                playSound Sfx.Swing.HK
                animate a.Sp.DonkeyKick 21 26

                phase Active

                effect Vfx.Dust {
                    At.Foot
                    transform (Scale(Axis.XY, 1.25))
                }

                set Vel.X 26
                set Friction 1.2
                animate a.Sp.DonkeyKick 27 30
                animate a.Sp.DonkeyKick 31 36

                phase Recovery
                clear Vel.X
                animate a.Sp.DonkeyKick 38 55
                animate a.Sp.DonkeyKick 60 65
            }
        }

        def STATE s.Sp.DonkeyKick.EX {
            stance Stand
            category Special
            require Grounded
            priority 1
            cost r.Energy 100
            trigger { command !B F KK }

            transitions {
                chain t.allSupers
                t.specialDashCancellable
            }

            attack {
                kick
                unique
                hitSound Sfx.Hit.Heavy
                damage 80
                damage r.Stamina 10 OnBlock
                gain r.Energy 10
                set Stun.MaxLevel
                set JuggleLimit p.JL.ExSpecials
                set BlockStun 12<frames>
                set KnockBack (26.0, 9.5) p.SlowGravity
                set HitFlags.WallBounce
                armorBreak
            }

            action {
                On ActionBegin {
                    superArmor
                    aura Vfx.Auras.EX
                    playSound Sfx.ActivateEX
                    enable BoxLayer.Layer2
                }

                On ActionEnd {
                    clear Vel.X
                    clear Acc.X
                }

                On DidHit {
                    set Friction 2.2
                    screenShake 20<frames> (6, 8)
                }

                phase Startup
                animate a.Sp.DonkeyKick 5 10
                playVoice v.Attack.Heavy
                animate a.Sp.DonkeyKick 11 21
                playSound Sfx.Swing.HK
                animate a.Sp.DonkeyKick 22 26

                phase Active

                effect Vfx.Dust {
                    At.Foot
                    transform (Scale(Axis.XY, 1.25))
                }

                set Vel.X 24
                set Friction 0.8
                frame a.Sp.DonkeyKick 27
                frame a.Sp.DonkeyKick 28
                frame a.Sp.DonkeyKick 30
                frame a.Sp.DonkeyKick 32
                frame a.Sp.DonkeyKick 34
                frame a.Sp.DonkeyKick 35

                phase Recovery
                disable HitBox ProximityBox
                clear Vel.X
                frame a.Sp.DonkeyKick 36 2<times>
                frame a.Sp.DonkeyKick 37 2<times>
                clearAura Vfx.Auras.EX
                animate a.Sp.DonkeyKick 38 59
                animate a.Sp.DonkeyKick 60 65
            }
        }
    }
