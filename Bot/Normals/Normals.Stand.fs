module PrototypeFighter.Scripts.Bot.Normals.StandNormals

open FGScript
open PrototypeFighter.Scripts
open PrototypeFighter.Scripts.Bot

let states =
    def PARTIAL {
        def STATE s.St.LP {
            stance Stand
            category Normal

            trigger { command LP }

            transitions {
                chain t.allSpecials
                chain t.allSupers

                transitions {
                    after 8<frames>
                    chain s.St.LP
                    chain s.Cr.LP
                }
            }

            attack {
                light
                strike
                punch
                looks High
                set Stun.Light
                damage 30
                gain r.Energy 10
                set JuggleLimit p.JL.Normals
                pushbackLinear
                set HitFlags.Flipout
            }

            action {
                phase Startup
                animate a.St.LP 0 1
                playVoice v.Attack.Light Skippable
                frame a.St.LP 2

                phase Active
                playSound Sfx.Swing.LP
                animate a.St.LP 3 5

                phase Recovery
                animate a.St.LP 6 12
            }
        }

        def STATE s.St.MP {
            stance Stand
            category Normal
            trigger { command MP }

            transitions {
                chain t.allSpecials 16<window>
                chain t.allSupers 16<window>

                chainTo s.Chain.MP_HP {
                    lenience 10<frames>
                    cancelWindow 30<frames>
                    before 9<frames>
                }
            }

            attack {
                medium
                strike
                punch
                set HitStun 22<frames>
                set BlockStun 21<frames>
                set HitStop 12<frames>
                damage 60
                damage r.Stamina 8 OnBlock
                gain r.Energy 20
                set JuggleLimit p.JL.Normals
                pushback OnHit 33
                pushbackFriction 0<percent>
            }

            action {
                phase Startup
                animate a.St.MP 0 2
                playVoice v.Attack.Medium Skippable
                animate a.St.MP 3 4
                // freeze 30<frames>

                phase Active
                playSound Sfx.Swing.MP
                animate a.St.MP 5 8

                phase Recovery
                animate a.St.MP 9 19
            }
        }

        def STATE s.St.HP {
            stance Stand
            category Normal

            trigger { command HP }

            let fullyCharged = var ()
            let chargeBend = var ()
            let chargeTime = 20

            transitions {
                condition fullyCharged
                chain t.allSupers
                chain s.Dash.F
            }

            attack {
                heavy
                strike
                punch
                damage 80
                damage r.Stamina 20 OnBlock
                gain r.Energy 30
                looks High
                set Stun.Level[6]
                set BlockStun 15<frames>
                set JuggleLimit p.JL.Normals
                set (On(CounterHit, Punish)) HitFlags.Stagger
                freeze (On(CounterHit, Punish)) 8<frames>
                freezeSlowMotion
            }

            action {
                On ActionBegin {
                    disable ArmorBox
                    clear fullyCharged
                }

                On DidHit {
                    If fullyCharged { screenShake 20<frames> (10, 12) }
                    Else { screenShake 15<frames> (7, 9) }
                }

                phase Startup
                animate a.St.HP 1 5

                If(
                    Query.Input {
                        command HP
                        hold 5<frames>
                    }
                ) {
                    set chargeBend 0
                    enable ArmorBox
                    On GotArmorHit { log "ARMOR: Absorbed attack" }

                    While(Query.Input { command HP } .& (Var.currentFrame .<= chargeTime)) {
                        pose a.St.HP 5
                        rotateBone bones.Spine Axis.Y chargeBend
                        sub chargeBend 2
                        frame
                    }
                }

                If(Var.currentFrame .> chargeTime) {
                    log "HP: Fully Charged"
                    set fullyCharged
                    add BlockStun 9<frames>
                    add HitStun 7<frames>
                    attackFreeze 15<frames> (On(CounterHit, Punish))

                    set (On Punish) HitFlags.CausesCrumple
                    hitSound Sfx.Hit.Power (On Punish)
                    hitSpark Vfx.HitSpark.PunishCrumple (On Punish)
                }

                move Forward 10
                frame a.St.HP 6
                move Forward 10
                frame a.St.HP 7
                playVoice v.Attack.Heavy Skippable
                move Forward 10
                frame a.St.HP 8
                move Forward 10
                frame a.St.HP 9
                move Forward 10

                phase Active
                playSound Sfx.Swing.HP
                animate a.St.HP 10 14

                phase Recovery
                animate a.St.HP 15 31
                frame a.St.HP 31
            }
        }

        def STATE s.St.LK {
            stance Stand
            category Normal

            trigger { command LK }

            transitions {
                chain t.allSpecials
                chain t.allSupers
            }

            attack {
                light
                strike
                kick
                looks Low
                damage 30
                gain r.Energy 10
                set (Stun.Light.AddHitStun 2)
                set JuggleLimit p.JL.Normals
                set HitFlags.Flipout
            }

            action {
                phase Startup
                animate a.St.LK 0 1
                playVoice v.Attack.Light Skippable
                animate a.St.LK 2 3

                phase Active
                playSound Sfx.Swing.LK
                animate a.St.LK 4 6

                phase Recovery
                animate a.St.LK 7 17
            }
        }

        def STATE s.St.MK {
            stance Stand
            category Normal

            trigger { command MK }

            transitions {
                chainTo s.St.MK {
                    condition (Query.StateComboOccurrences(s.St.MK) == 1)
                    call "ApplyMinDamageScaling" (args 30)
                    cancelWindow 36<frames>
                    lenience 16<frames>
                    after 20<frames>
                    skip 6<frames>
                }

                chainTo s.Chain.MP_HP_HK {
                    condition (Query.StateComboOccurrences(s.St.MK) == 2)
                    cancelWindow 30<frames>
                    lenience 12<frames>
                }
            }

            attack {
                medium
                strike
                kick
                damage 60
                damage r.Stamina 15 OnBlock
                gain r.Energy 15
                set Stun.Level[4]
                set JuggleLimit p.JL.Normals
            }

            action {
                phase Startup
                animate a.St.MK 0 1
                playVoice v.Attack.Medium Skippable
                animate a.St.MK 2 8

                phase Active
                playSound Sfx.Swing.MK
                animate a.St.MK 9 11

                phase Recovery
                animate a.St.MK 12 28
            }
        }

        def STATE s.St.HK {
            stance Stand
            category Normal

            trigger { command HK }

            attack {
                heavy
                strike
                kick
                looks High
                damage 90
                damage r.Stamina 20 OnBlock
                gain r.Energy 40
                set HitStun 28<frames>
                set BlockStun 14<frames>
                set HitStop 13<frames>
                set JuggleLimit p.JL.Normals
                pushback OnBlock 25
                pushback OnHit 40
                pushbackFriction 80<percent>
                set Air KnockBack (On(CounterHit, Punish)) (5, 8.5) p.SlowGravity
                set (On Punish) HitFlags.CausesCrumple
                hitSound (On Punish) Sfx.Hit.Power
                hitSpark (On Punish) Vfx.HitSpark.PunishCrumple
                freeze (On CounterHit) 10<frames>
                freeze (On Punish) 30<frames>
                freezeSlowMotion
            }

            action {
                // Ping test
                send Signal.Opponent (num 1) Var.currentRoundFrame

                On DidHit { screenShake 20<frames> (10, 12) }

                phase Startup
                animate a.St.HK 0 2
                playVoice v.Attack.Heavy Skippable
                animate a.St.HK 3 11

                phase Active
                playSound Sfx.Swing.HK
                animate a.St.HK 12 15

                phase Recovery
                animate a.St.HK 16 34
            }
        }
    }
