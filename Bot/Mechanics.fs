module PrototypeFighter.Scripts.Bot.MechanicsStates

open FGScript
open PrototypeFighter.Scripts
open Macros

let all =
    def PARTIAL {
        def STATE s.System.PushBlock {
            stance Stand
            category Special
            cost r.Stamina 150

            trigger { command F (HP + HK) }

            attack {
                strike
                damage 0
                force Hit
                pushback OnHit 60
                pushback OnBlock 25
                pushbackTime OnHit 12<frames>
                pushbackFriction 100<percent>
                set BlockStun 20<frames>
                set HitStop 9<frames>
                armorBreak
                set KnockBack (6, 8) 0.8
                set HitFlags.SoftKnockDown
            }

            action {
                On ActionBegin {
                    enable FullyInvuln 20<frames>
                    enable BoxLayer.Layer2
                    playSound Sfx.ActivateEX
                    playSound Sfx.Blink

                    effect Vfx.Blink {
                        Target.Self
                        transform [ Translate(Axis.Y, 80) ]
                    }
                }

                phase Startup
                frame a.Sp.Fireball 1
                freeze 5<frames>
                move Forward 10
                fitAnimate (num 10) a.Sp.Fireball 5 29
                move Forward 10
                frame a.Sp.Fireball 30
                move Forward 10

                phase Active
                animate a.Sp.Fireball 31 33

                phase Recovery
                fitAnimate (num 37) a.Sp.Fireball 45 65
            }
        }

        def STATE s.System.DashBreak {
            stance Stand
            category Movement
            cost r.Stamina 100
            allow Meta.Block.All When (Var.currentFrame .> 8)

            trigger {
                command (MP + MK)
                lenience 4<frames>
                strict false
            }

            transitions {
                after 5<frames> s.Dash.F
                after 8<frames> s.Dash.B
                after 8<frames> t.allAttacks
                after 8<frames> t.allJumps
            }

            let carryMomentum = var ()

            action {
                On ActionBegin {
                    clear carryMomentum
                    aura Vfx.Auras.White 2<frames>
                    playSound Sfx.Blink
                    playSound Sfx.Blink
                    gainCooldown r.Stamina 90<frames>
                }

                On GotHit { clear carryMomentum }
                On GotThrown { clear carryMomentum }
                On DidBlock { clear carryMomentum }

                On ActionEnd {
                    If(carryMomentum) {
                        log "apply" Var.currentFrame
                        applyMomentum
                    }

                    Else {
                        log "STOP" Var.currentFrame
                        stop
                    }
                }

                phase Recovery
                set Vel.X (95 %= p.DashSpeed)
                animate Blend a.Dash.F a.Cr.Idle 4
                set Friction (Calc.Slice(5<percent>, Vel.X))
                animate a.Cr.Idle 5 8
                set carryMomentum
                log "carry" carryMomentum
                animate Blend a.Cr.Idle a.St.Idle 5
            }
        }

        def STATE s.WakeUp.RollForward {
            category Movement
            stance Stand
            allow Meta.Block.Grounded
            cost r.Stamina 100

            action {
                On ActionBegin { gainCooldown r.Stamina 60<frames> }

                bringToFront
                set Vel.X 10
                set Friction 0.2

                On ActionEnd {
                    clear Vel.X
                    clear Friction
                }

                effect Vfx.Blink {
                    Target.Self
                    transform (Translate(Axis.Y, 50))
                }

                playSound Sfx.Blink
                animate a.WakeUp.RollForward 1 20
                throwReaction Punish
                animate a.WakeUp.RollForward 21 30
            }
        }

        def STATE s.WakeUp.RollBackward {
            category Movement
            stance Stand
            allow Meta.Block.Grounded
            cost r.Stamina 100

            action {
                On ActionBegin {
                    gainCooldown r.Stamina 60<frames>
                    flipFacingSide
                }

                bringToFront
                set Vel.X 10
                set Acc.X -0.4

                On ActionEnd {
                    clear Vel.X
                    clear Acc.X
                    applyFacingSide
                }

                effect Vfx.Blink {
                    Target.Self
                    transform (Translate(Axis.Y, 50))
                }

                playSound Sfx.Blink
                animate a.WakeUp.RollForward 1 20
                throwReaction Punish
                animate a.WakeUp.RollForward 21 30
            }
        }

        def FUNC "CheckRoll" {
            If(
                Query.Input {
                    command F
                    hold 15<frames>
                }
            ) {
                requestState s.WakeUp.RollForward
                pass
            }

            If(
                Query.Input {
                    command B
                    hold 15<frames>
                }
            ) {
                requestState s.WakeUp.RollBackward
                pass
            }
        }
    }
