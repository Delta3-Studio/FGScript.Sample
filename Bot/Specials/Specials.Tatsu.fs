module PrototypeFighter.Scripts.Bot.Specials.TatsuStates

open FGScript
open PrototypeFighter.Scripts
open PrototypeFighter.Scripts.Bot

let all =
    def PARTIAL {
        def STATE s.Sp.Tatsu.L {
            stance Stand
            category Special

            trigger { command HCB LK }

            attack {
                strike
                light
                kick
                looks High
                hitSound Sfx.Hit.Heavy
                force Stand
                damage 80
                gain r.Energy 45
                set Stun.MaxLevel
                set JuggleLimit p.JL.Specials
                set KnockBack OnHit (5.0, 8.5) p.FallGravity
                set KnockUp (On(CounterHit, Punish)) (1, 12) p.SlowGravity
                pushback (On(CounterHit, Punish)) 10
                armorBreak
                set Arg1 1
            }

            action {
                On ActionBegin {
                    set Vel.X 6
                    set Gravity 0
                }

                On ActionEnd {
                    set Vel.X 0
                    set Offset.Y 0
                }

                On DidHit { screenShake 20<frames> (4, 6) }

                phase Startup
                animate a.Sp.Tatsu.Start 1 4
                frame a.Sp.Tatsu.Start 6
                frame a.Sp.Tatsu.Start 7
                frame a.Sp.Tatsu.Start 9
                frame a.Sp.Tatsu.Start 10
                playVoice v.Sp.Tatsu (Pitch 2<percent>)
                effect Vfx.Dust { At.Foot }
                stance Airborne
                move Upward 10
                frame a.Sp.Tatsu.Start 12
                frame a.Sp.Tatsu.Start 13
                move Upward 10
                frame a.Sp.Tatsu.Start 15
                frame a.Sp.Tatsu.Start 16
                move Upward 10

                phase Active
                playSound Sfx.Swing.HK
                animate a.Sp.Tatsu.Loop 0 2

                phase Recovery
                set Friction 0.3
                move Downward 5
                animate a.Sp.Tatsu.Loop 3 6
                move Downward 5
                animate a.Sp.Tatsu.End 3 10
                move Downward 10
                animate a.Sp.Tatsu.End 11 15
                move Downward 10
                stance Default
                animate a.Sp.Tatsu.End 16 31
            }
        }

        def STATE s.Sp.Tatsu.M {
            stance Stand
            category Special

            trigger { command HCB MK }

            attack {
                strike
                medium
                kick
                looks High
                hitSound Sfx.Hit.Heavy
                force Stand
                damage 50
                gain r.Energy 25
                set Stun.MaxLevel
                set JuggleStart 4
                set JuggleIncrease 2
                set JuggleLimit p.JL.Specials
                pushbackFriction 100<percent>
                pushback OnHit 80
                set Air KnockBack (5, 5) p.FallGravity
            }

            action {
                On ActionBegin {
                    set Vel.X 6
                    set Gravity 0
                    disable ClashBox
                }

                On ActionEnd {
                    set Vel.X 0
                    set Offset.Y 0
                }

                On DidHit { screenShake 20<frames> (8, 10) }

                phase Startup
                animate a.Sp.Tatsu.Start 1 4
                animate a.Sp.Tatsu.Start 6 10
                playVoice v.Sp.Tatsu (Pitch 2<percent>)
                effect Vfx.Dust { At.Foot }
                stance Airborne
                move Upward 10
                animate a.Sp.Tatsu.Start 12 13
                move Upward 10
                set BoxLayer.Layer2
                animate a.Sp.Tatsu.Start 14 16
                move Upward 10

                phase Active
                playSound Sfx.Swing.HK
                animate a.Sp.Tatsu.Loop 0 5
                animate a.Sp.Tatsu.Loop 9 15
                animate a.Sp.Tatsu.Loop 19 23

                resetAttackKnock Air
                attack KnockBack (5.0, 8.5) p.FallGravity
                hitAgain
                add JuggleLimit 2
                playSound Sfx.Swing.HK
                pushback OnHit 10
                animate a.Sp.Tatsu.Loop 0 2

                phase Recovery
                set Friction 0.3
                move Downward 5
                animate a.Sp.Tatsu.Loop 3 6
                move Downward 5
                animate a.Sp.Tatsu.End 3 10
                move Downward 10
                animate a.Sp.Tatsu.End 11 15
                move Downward 10
                stance Default
                animate a.Sp.Tatsu.End 16 31
            }
        }

        def STATE s.Sp.Tatsu.H {
            stance Stand
            category Special

            trigger { command HCB HK }

            attack {
                strike
                heavy
                kick
                looks High
                hitSound Sfx.Hit.Heavy
                force Stand
                damage 40
                gain r.Energy 25
                set Stun.MaxLevel
                set JuggleStart 4
                set JuggleIncrease 2
                set JuggleLimit p.JL.Specials
                pushback OnHit 80
                pushbackFriction 100<percent>
                set Air KnockBack (5, 5) p.FallGravity
            }

            action {
                On ActionBegin {
                    set Vel.X 6
                    set Gravity 0
                    disable ClashBox
                }

                On ActionEnd {
                    set Vel.X 0
                    set Offset.Y 0
                }

                On DidHit { screenShake 20<frames> (8, 10) }

                phase Startup
                animate a.Sp.Tatsu.Start 1 10
                playVoice v.Sp.Tatsu (Pitch 2<percent>)
                effect Vfx.Dust { At.Foot }
                stance Airborne
                move Upward 10
                animate a.Sp.Tatsu.Start 11 13
                move Upward 10
                animate a.Sp.Tatsu.Start 14 16
                move Upward 10

                phase Active
                playSound Sfx.Swing.HK
                animate a.Sp.Tatsu.Loop 0 5
                animate a.Sp.Tatsu.Loop 9 15
                animate a.Sp.Tatsu.Loop 19 23

                resetAttackKnock Air
                attack KnockBack (1, 8) p.FallGravity
                hitAgain
                attack Arg1 2
                add JuggleLimit JuggleIncrease
                playSound Sfx.Swing.HK
                animate a.Sp.Tatsu.Loop 0 5
                animate a.Sp.Tatsu.Loop 9 15
                animate a.Sp.Tatsu.Loop 19 23

                hitAgain
                add JuggleLimit JuggleIncrease
                attack KnockUp (5.0, 11.5) p.KnockGravity
                pushback OnHit 30
                playSound Sfx.Swing.HK
                animate a.Sp.Tatsu.Loop 0 2

                phase Recovery
                set Friction 0.3
                move Downward 5
                animate a.Sp.Tatsu.Loop 3 6
                move Downward 5
                animate a.Sp.Tatsu.End 3 10
                move Downward 10
                animate a.Sp.Tatsu.End 11 15
                move Downward 10
                stance Default
                animate a.Sp.Tatsu.End 16 31
            }
        }

        def STATE s.Sp.Tatsu.EX {
            stance Stand
            category Special
            priority 1
            cost r.Energy 100

            trigger { command HCB KK }

            transitions {
                t.specialDashCancellable
                chain t.allSupers
            }

            attack {
                unique
                strike
                kick
                looks High
                hitSound Sfx.Hit.Heavy
                force Stand
                damage 30
                gain r.Energy 7.5
                set BlockStun 16<frames>
                set HitStop 8<frames>
                set HitStun 12<frames>
                set JuggleLimit p.JL.ExSpecials
                set KnockUp (0.0, 2.5) p.KnockGravity
                pushback OnBlock 60
                pushbackFriction 100<percent>
                transport At.Hint Axis.X
            }

            let pushAmount = 220

            let dustEffects = [
                effect Vfx.Dust {
                    Floor
                    transform (Translate(Axis.X, -50)) (Scale(Axis.XYZ, 0.8)) (Rotate(Axis.Z, -15.<deg>))
                }

                effect Vfx.Dust {
                    Floor
                    transform (Translate(Axis.X, 50)) (Scale(Axis.XYZ, 0.8)) (Rotate(Axis.Z, -165.<deg>))
                }
            ]

            action {
                On ActionBegin {
                    clear Vel.X
                    clear Gravity
                    disable ClashBox
                    enable Intangible
                    set BoxLayer.Layer2 BoxLayer.Layer3
                    aura Vfx.Auras.EX
                    playSound Sfx.ActivateEX
                }

                On ActionEnd {
                    set Offset.Y 0
                    disable Intangible
                }

                phase Startup
                animate a.Sp.Tatsu.Start 1 4
                frame a.Sp.Tatsu.Start 6
                playVoice v.Sp.Tatsu (Pitch 3<percent>)
                animate a.Sp.Tatsu.Start 7 10
                load dustEffects
                stance Airborne
                move Upward 10
                animate a.Sp.Tatsu.Start 12 13
                move Upward 10
                animate a.Sp.Tatsu.Start 15 16
                move Upward 10

                phase Active

                Repeat 2<times> {
                    vacuum OnHit pushAmount
                    playSound Sfx.Swing.HK
                    animate a.Sp.Tatsu.Loop 0 2
                    frame a.Sp.Tatsu.Loop 3
                    frame a.Sp.Tatsu.Loop 5
                    animate a.Sp.Tatsu.Loop 9 10
                    hitAgain
                    inc JuggleLimit
                    pushback OnHit pushAmount
                    animate a.Sp.Tatsu.Loop 13 15
                    frame a.Sp.Tatsu.Loop 16
                    frame a.Sp.Tatsu.Loop 17
                    frame a.Sp.Tatsu.Loop 19
                    frame a.Sp.Tatsu.Loop 23
                    load dustEffects
                    hitAgain
                    inc JuggleLimit
                }

                attack KnockUp (5.0, 12.5) p.KnockGravity
                pushback OnHit 30
                playSound Sfx.Swing.HK
                animate a.Sp.Tatsu.Loop 0 2

                phase Recovery
                clearAura Vfx.Auras.EX
                move Downward 5
                animate a.Sp.Tatsu.Loop 3 6
                move Downward 5
                animate a.Sp.Tatsu.End 3 10
                move Downward 10
                animate a.Sp.Tatsu.End 11 15
                move Downward 10
                stance Default
                animate a.Sp.Tatsu.End 16 31
            }
        }
    }
