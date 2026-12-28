module PrototypeFighter.Scripts.Bot.Movement.DashStates

open FGScript
open PrototypeFighter.Scripts
open PrototypeFighter.Scripts.Bot
open PrototypeFighter.Scripts.Macros

let all =
    def PARTIAL {
        def STATE s.Dash.F {
            stance Stand
            category Movement

            trigger {
                command F F
                strict
            }

            trigger { command Extra1 }

            transitions {
                before p.KaraFrames t.allSpecials When !Var.fromContactCancel
                between (8<frames>, 12<frames>) s.System.DashBreak
            }

            action {
                On ActionBegin { stop }
                On ActionEnd { stop }
                On EachFrame { gain r.Stamina p.StaminaRecovery.Fast }

                set Vel.X (20 %= p.DashSpeed)
                animate a.Dash.F 0 2

                set Vel.X (40 %= p.DashSpeed)
                animate a.Dash.F 3 5

                playSound Sfx.Dash
                effect Vfx.Dust { At.Foot }

                set Vel.X p.DashSpeed
                animate a.Dash.F 6 10

                set Friction (5 %= p.DashSpeed)
                animate a.Dash.F 11 18
            }
        }

        def STATE s.Dash.B {
            stance Stand
            category Movement
            priority 1
            trigger { command B B }
            trigger { command (B + Extra1) }

            transitions { before p.KaraFrames t.allSpecials }

            action {
                On ActionBegin { stop }
                On ActionEnd { stop }
                On EachFrame { gain r.Stamina p.StaminaRecovery.Slow }

                set Vel.X (20 %= p.BackdashSpeed)
                frame a.Dash.B 0
                frame a.Dash.B 1

                set Vel.X (40 %= p.BackdashSpeed)
                animate a.Dash.B 2 5

                playSound Sfx.Dash

                effect Vfx.Dust {
                    At.Foot
                    transform (Flip Axis.X)
                }

                set Vel.X p.BackdashSpeed
                animate a.Dash.B 6 10

                set Friction (5 %= p.BackdashSpeed)
                animate a.Dash.B 12 22
            }
        }

        def STATE s.Dash.Air {
            stance Airborne
            category Movement
            require Airborne
            priority 1
            cost r.Stamina 100
            next s.Jump.Landing
            condition (var Pos.Y .>= 80)

            trigger {
                strict false
                command F F
            }

            trigger {
                strict false
                command Extra1
            }

            let falling = var ()

            transitions {
                condition falling
                t.airNormals
                t.airborneSpecials
            }

            action {
                On ActionBegin {
                    stop
                    clear falling
                    aura Vfx.Auras.White 4<frames>
                    playSound Sfx.Blink

                    strikeReaction CounterHit
                    force Air KnockUp (3, 8) p.FallGravity
                }

                animate a.Dash.Air 0 4
                set Vel.X (40 %= p.AirDashSpeed)
                frame a.Dash.Air 5
                playSound Sfx.Dash

                set Vel.X p.AirDashSpeed
                frame a.Dash.Air 5 5<times>

                set Gravity p.Gravity
                set Friction (5 %= p.AirDashSpeed)
                frame a.Dash.Air 5 5<times>

                set falling
                On Landing { exit }
                fitAnimate Var.Body.currentFallFrames a.Dash.Air 10 14
                Loop { frame }
            }
        }
    }
