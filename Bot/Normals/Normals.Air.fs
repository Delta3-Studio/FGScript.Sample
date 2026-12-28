module PrototypeFighter.Scripts.Bot.Normals.AirNormals

open FGScript
open PrototypeFighter.Scripts
open PrototypeFighter.Scripts.Bot

let states =
    def PARTIAL {
        def STATE s.Jump.LP {
            stance Airborne
            category Normal
            keepFacingSide
            next s.Jump.Landing

            trigger {
                strict false
                command LP
            }

            transitions { t.airDashCancellable }

            attack {
                light
                punch
                damage 30
                gain r.Energy 10
                set Stun.Light
                set JuggleLimit p.JL.AirNormals
                set HitFlags.Flipout
            }

            action {
                On Landing { exit }

                phase Startup
                animate a.Jump.LP 1 2
                playVoice v.Attack.Light Skippable
                animate a.Jump.LP 3 4

                phase Active
                playSound Sfx.Swing.LP
                frame a.Jump.LP 5 10<times>
                phase Recovery
                animate a.Jump.LP 6 25
                Loop { frame }
            }
        }

        def STATE s.Jump.MP {
            stance Airborne
            category Normal
            keepFacingSide
            next s.Jump.Landing

            trigger {
                strict false
                command MP
            }

            transitions {
                chain t.airborneSpecials
                t.airDashCancellable
            }

            attack {
                medium
                punch
                damage 35
                gain r.Energy 10
                set Stun.Medium
                set JuggleLimit 8
                set Air KnockBack (3.5, 8.5) p.FallGravity
            }

            action {
                On Landing { exit }

                phase Startup
                animate a.Jump.MP 0 1
                playVoice v.Attack.Medium Skippable
                animate a.Jump.MP 2 6

                phase Active
                playSound Sfx.Swing.MK
                animate a.Jump.MP 7 9
                hitAgain
                inc JuggleLimit
                frame a.Jump.MP 9 2<times>

                phase Recovery
                animate a.Jump.MP 10 29
                Loop { frame }
            }
        }

        def STATE s.Jump.HP {
            stance Airborne
            category Normal
            keepFacingSide
            next s.Jump.Landing

            trigger {
                strict false
                command HP
            }

            transitions { t.airDashCancellable }

            attack {
                heavy
                punch
                damage 80
                damage r.Stamina 10 OnBlock
                gain r.Energy 35
                set Stun.Heavy
                set JuggleLimit p.JL.Normals
                set (On(CounterHit, Punish)) HitFlags.SpikeDown HitFlags.GroundBounce
            }

            action {
                On Landing { exit }
                phase Startup
                animate a.Jump.HP 0 1
                playVoice v.Attack.Heavy Skippable
                animate a.Jump.HP 2 7

                phase Active
                playSound Sfx.Swing.HP
                frame a.Jump.HP 8 6<times>
                phase Recovery
                animate a.Jump.HP 9 28
                Loop { frame }
            }
        }

        def STATE s.Jump.LK {
            stance Airborne
            category Normal
            keepFacingSide
            next s.Jump.Landing

            trigger {
                strict false
                command LK
            }

            attack {
                light
                kick
                damage 30
                gain r.Energy 10
                set Stun.Light
                set JuggleLimit p.JL.Normals
                set HitFlags.Flipout
            }

            action {
                On Landing { exit }
                phase Startup
                animate a.Jump.LK 0 1
                playVoice v.Attack.Light Skippable
                animate a.Jump.LK 2 4

                phase Active
                playSound Sfx.Swing.MK
                frame a.Jump.LK 5 10<times>
                phase Recovery
                animate a.Jump.LK 6 25
                Loop { frame }
            }
        }

        def STATE s.Jump.MK {
            stance Airborne
            category Normal
            keepFacingSide
            next s.Jump.Landing

            trigger {
                strict false
                command MK
            }

            transitions { chain s.Chain.jMK_jHK }

            attack {
                medium
                kick
                damage 50
                gain r.Energy 20
                set Stun.Medium
                set JuggleLimit p.JL.Normals
            }

            action {
                On Landing { exit }
                phase Startup
                animate a.Jump.MK 0 1
                playVoice v.Attack.Medium Skippable
                animate a.Jump.MK 2 5

                phase Active
                playSound Sfx.Swing.MK
                frame a.Jump.MK 6 6<times>
                phase Recovery
                animate a.Jump.MK 7 26
                Loop { frame }
            }
        }


        def STATE s.Jump.HK {
            stance Airborne
            category Normal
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
                damage r.Stamina 15 OnBlock
                gain r.Energy 40
                set Stun.Heavy
                set JuggleLimit p.JL.Normals
                set Air KnockUp (On(CounterHit, Punish)) (4.5, 10.0) p.Gravity
                set HitFlags.Flipout
            }

            action {
                On Landing { exit }
                phase Startup
                animate a.Jump.HK 0 1
                playVoice v.Attack.Heavy Skippable
                animate a.Jump.HK 2 8

                phase Active
                playSound Sfx.Swing.HK
                frame a.Jump.HK 9 8<times>
                phase Recovery
                animate a.Jump.HK 10 29
                Loop { frame }
            }
        }
    }
