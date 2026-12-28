module PrototypeFighter.Scripts.Bot.Normals.CrouchNormals

open FGScript
open PrototypeFighter.Scripts
open PrototypeFighter.Scripts.Bot

let states =
    def PARTIAL {
        def STATE s.Cr.LP {
            stance Crouch
            category Normal
            priority 1

            trigger {
                command D LP
                strict false
            }

            transitions {
                chain t.allSpecials
                chain t.allSupers

                transitions {
                    after 8<frames>
                    chain s.Cr.LK
                    chain s.Cr.LP
                    chain s.St.LP
                }
            }

            attack {
                light
                strike
                punch
                damage 30
                gain r.Energy 10
                set Stun.Light
                set JuggleLimit p.JL.Normals
                pushbackLinear
                set HitFlags.Flipout
            }

            action {
                phase Startup
                animate a.Cr.LP 0 2

                phase Active
                playSound Sfx.Swing.LP
                animate a.Cr.LP 3 4

                phase Recovery
                animate a.Cr.LP 5 13
            }
        }

        def STATE s.Cr.MP {
            stance Crouch
            category Normal
            priority 1

            trigger {
                command D MP
                strict false
            }

            transitions {
                chain t.allSpecials
                chain t.allSupers

                chainTo s.Chain.cMP_cHP {
                    lenience 10<frames>
                    cancelWindow 30<frames>
                    before 9<frames>
                }
            }

            attack {
                medium
                strike
                punch
                damage 60
                damage r.Stamina 8 OnBlock
                gain r.Energy 20
                set Stun.Medium
                set JuggleLimit p.JL.Normals
                initialScaling 95<percent>
                pushback 30
            }

            action {
                phase Startup
                animate a.Cr.MP 0 1
                playVoice v.Attack.Medium Skippable
                animate a.Cr.MP 2 4

                phase Active
                playSound Sfx.Swing.MP
                animate a.Cr.MP 5 8

                phase Recovery
                animate a.Cr.MP 9 21
            }
        }

        def STATE s.Cr.HP {
            stance Crouch
            category Normal
            priority 1

            trigger {
                command D HP
                strict false
            }

            transitions {
                chain t.allSpecials
                chain t.allSupers


                chainTo t.allJumps {
                    On(CounterHit)
                    call "StaminaCancelBlink"
                }
            }

            attack {
                heavy
                strike
                punch
                damage 80
                damage r.Stamina 20 OnBlock
                gain r.Energy 40
                set Stun.Level[6]
                extra HitStun 2<frames>
                set JuggleLimit p.JL.Normals
                set Air KnockUp (On Punish) (1.5, 15.0) p.FallGravity
                set Air KnockUp (On CounterHit) (1.5, 8.5) p.FallGravity
            }

            action {
                phase Startup
                animate a.Cr.HP 0 1
                playVoice v.Attack.Heavy Skippable
                animate a.Cr.HP 2 7

                phase Active
                playSound Sfx.Swing.HP
                animate a.Cr.HP 8 13

                phase Recovery
                animate a.Cr.HP 14 34
            }
        }

        def STATE s.Cr.LK {
            stance Crouch
            category Normal
            priority 1

            trigger {
                command D LK
                strict false
            }

            transitions {
                chain s.Cr.LP
                chain s.St.LP
                after 15<frames> 4<skip> s.Cr.LK
            }

            attack {
                light
                strike
                kick
                guard Low
                damage 20
                gain r.Energy 10
                set Stun.Light
                set JuggleLimit p.JL.Normals
                set HitFlags.Flipout
            }

            action {
                phase Startup
                animate a.Cr.LK 1 2
                playVoice v.Attack.Light Skippable
                animate a.Cr.LK 3 4

                phase Active
                playSound Sfx.Swing.LK
                animate a.Cr.LK 5 6

                phase Recovery
                animate a.Cr.LK 7 16
            }
        }

        def STATE s.Cr.MK {
            stance Crouch
            category Normal
            priority 1

            trigger {
                command D MK
                strict false
            }

            transitions {
                cancelWindow 26<frames>
                chain t.allSpecials
                chain t.allSupers
            }

            attack {
                medium
                strike
                kick
                guard Low
                damage 50
                damage r.Stamina 5 OnBlock
                gain r.Energy 15
                set Stun.Level[4]
                set JuggleLimit p.JL.Normals
                set HitFlags.Flipout
            }

            action {
                phase Startup
                animate a.Cr.MK 0 1
                playVoice v.Attack.Medium Skippable
                animate a.Cr.MK 2 6

                phase Active
                playSound Sfx.Swing.MK
                animate a.Cr.MK 7 9

                phase Recovery
                animate a.Cr.MK 10 28
            }
        }

        def STATE s.Cr.HK {
            stance Crouch
            category Normal
            priority 1

            trigger {
                command D HK
                strict false
            }

            attack {
                heavy
                strike
                kick
                guard Low
                damage 90
                damage r.Stamina 20 OnBlock
                gain r.Energy 30
                set Stun.Heavy
                set BlockStun 14<frames>
                set JuggleLimit p.JL.Normals
                pushback OnBlock 25
                pushback OnHit 50
                downTime 10<frames>
                set HitFlags.Sweep
                set (On(Punish, CounterHit)) HitFlags.HardKnockDown
            }

            action {
                phase Startup
                animate a.Cr.HK 0 1
                playVoice v.Attack.Heavy Skippable
                animate a.Cr.HK 2 7

                phase Active
                playSound Sfx.Swing.HK
                animate a.Cr.HK 8 10

                phase Recovery
                animate a.Cr.HK 11 33
            }
        }
    }
