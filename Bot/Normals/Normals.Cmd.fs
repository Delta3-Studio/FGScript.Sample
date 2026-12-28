module PrototypeFighter.Scripts.Bot.Normals.CmdNormals

open FGScript
open PrototypeFighter.Scripts
open PrototypeFighter.Scripts.Bot

let states =
    def PARTIAL {
        def STATE s.St.F_MP {
            stance Stand
            category CommandNormal
            priority 1

            trigger { command F MP }

            attack {
                medium
                punch
                guard High
                damage 15
                gain r.Energy 10
                pushback OnBlock 8
                pushback OnHit 20
                set HitStun 20<frames>
                set BlockStun 14<frames>
                set HitStop 11<frames>
                set JuggleLimit 1
                set HitFlags.Flipout
            }

            action {
                phase Startup
                animate a.St.F_MP 1 14
                playVoice v.Attack.Medium
                animate a.St.F_MP 15 19

                phase Active
                playSound Sfx.Swing.MP
                animate a.St.F_MP 20 22
                hitAgain
                frame a.St.F_MP 23

                phase Recovery
                animate a.St.F_MP 25 42
            }
        }

        def STATE s.St.B_MK {
            stance Stand
            category CommandNormal
            priority 1

            trigger { command B MK }

            attack {
                heavy
                kick
                damage 40
                gain r.Energy 20
                set Stun.Medium
                set KnockUp (1.5, 14.0) p.FallGravity
                set Air KnockUp (1.5, 12.0) p.FallGravity
                set JuggleStart 2
                set JuggleIncrease 3
                set JuggleLimit 10
                pushback OnHit 40
                addScaling 10<percent>
            }

            action {
                phase Startup
                animate a.St.B_MK 1 4
                playVoice v.Attack.Medium Skippable
                animate a.St.B_MK 5 9

                phase Active
                playSound Sfx.Swing.MK
                animate a.St.B_MK 10 15

                phase Recovery
                animate a.St.B_MK 16 35
            }
        }

        def STATE s.Chain.MP_HP {
            stance Stand
            category Normal

            trigger {
                command HP
                inputWindow 16<frames>
            }

            transitions { chain s.Chain.MP_HP_HK 30<window> 10<lenience> }

            attack {
                heavy
                strike
                punch
                looks High
                damage 60
                damage r.Stamina 10 OnBlock
                gain r.Energy 25
                set Stun.Heavy
                maxScaling 95<percent>
                pushbackFriction 90<percent>
            }

            useAction s.St.HP
        }

        def STATE s.Chain.MP_HP_HK {
            stance Stand
            category CommandNormal

            trigger {
                command HK
                inputWindow 16<frames>
            }

            transitions {
                chain t.allSupers
                t.specialDashCancellable
            }

            attack {
                heavy
                strike
                kick
                looks High
                damage 90
                damage r.Stamina 15 OnBlock
                gain r.Energy 30
                set Stun.Heavy
                set KnockBack (5.4, 8.0) p.KnockGravity
            }

            useAction s.St.HK
        }

        def STATE s.Chain.cMP_cHP {
            stance Stand
            category CommandNormal
            priority 1

            trigger {
                command D HP
                strict false
                inputWindow 16<frames>
            }

            transitions {
                cancelWindow 24<frames>
                chain t.allSpecials
                chain t.allSupers
                chain t.allJumps
            }

            attack {
                heavy
                strike
                punch
                damage 50
                damage r.Stamina 10 OnBlock
                gain r.Energy 20
                set Stun.Heavy
                set JuggleStart 2
                set JuggleLimit 10
                set KnockUp (1.2, 14.0) p.FallGravity
                pushback OnHit 50
            }

            useAction s.Cr.HP
        }

        def STATE s.Chain.jMK_jHK {
            stance Airborne
            category CommandNormal
            keepFacingSide
            next s.Jump.Landing

            trigger {
                strict false
                command HK
            }

            attack {
                heavy
                kick
                damage 80
                gain r.Energy 20
                set Stun.Heavy
                set HitFlags.SpikeDown
            }

            useAction s.Jump.HK
        }
    }
