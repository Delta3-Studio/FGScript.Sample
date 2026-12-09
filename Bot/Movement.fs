module PrototypeFighter.Scripts.Bot.Movement

open FGScript
open PrototypeFighter.Scripts
open PrototypeFighter.Scripts.Macros

let states =
    def PARTIAL {
        def STATE s.Walk.F {
            stance Stand
            category Movement
            validateNeutral

            trigger {
                command F
                lenience 0<frames>
                skipRelease
            }

            transitions {
                t.allAttacks
                t.allJumps
                t.allDashes
                t.regularThrows
                s.Cr.Neutral
                s.Walk.B
            }

            action {
                On ActionBegin { clear Friction }
                On ActionEnd { clear Vel.X }

                On EachFrame {
                    gain r.Stamina p.StaminaRecovery.Fast
                    Unless(Query.input F) { exit }
                }

                // the first frame has 25% of the horizontal speed
                set Vel.X (25 %= p.WalkSpeed)

                Timer 1<frames> {
                    boundState
                    set Vel.X p.WalkSpeed
                }

                If(Query.LastCategory(Guard, Blockstun)) {
                    animate Blend (a.St.Guard, 34) a.Walk.F 0 10
                    goto "walk"
                }

                If(Query.LastState s.WakeUp.FaceUp) {
                    animate Blend (a.WakeUp.FaceUp, 31) a.Walk.F 0 10
                    goto "walk"
                }

                If(Query.LastState s.WakeUp.FaceDown) {
                    animate Blend (a.WakeUp.FaceDown, 31) a.Walk.F 0 10
                    goto "walk"
                }

                animate Blend a.St.Idle a.Walk.F 0 10

                label "walk"
                animate a.Walk.F 1 17
                playSound Sfx.FootStep
                animate a.Walk.F 18 46
                playSound Sfx.FootStep
                animate a.Walk.F 47 61

                Loop {
                    animate a.Walk.F 0 17
                    playSound Sfx.FootStep
                    animate a.Walk.F 18 46
                    playSound Sfx.FootStep
                    animate a.Walk.F 47 61
                }
            }
        }

        def STATE s.Walk.B {
            stance Stand
            category Movement
            allow Meta.Guard.All
            validateNeutral

            trigger {
                command B
                lenience 0<frames>
                skipRelease
            }

            transitions {
                t.allAttacks
                t.allJumps
                t.allDashes
                t.regularThrows
                s.Cr.Neutral
                s.Walk.F
            // except s.St.HK // just for testing
            }

            action {
                On ActionBegin { clear Friction }
                On ActionEnd { clear Vel.X }

                On EachFrame {
                    gain r.Stamina p.StaminaRecovery.Slow
                    Unless(Query.input B) { exit }
                }

                // the first frame has 25% of the horizontal speed
                set Vel.X (25 %= p.BackWalkSpeed)

                Timer 1<frames> {
                    boundState
                    set Vel.X p.BackWalkSpeed
                }

                If(Query.LastCategory(Guard, Blockstun)) {
                    animate Blend (a.St.Guard, 34) a.Walk.B 0 10
                    goto "walk"
                }

                If(Query.LastState s.WakeUp.FaceUp) {
                    animate Blend (a.WakeUp.FaceUp, 31) a.Walk.B 0 10
                    goto "walk"
                }

                If(Query.LastState s.WakeUp.FaceDown) {
                    animate Blend (a.WakeUp.FaceDown, 31) a.Walk.B 0 10
                    goto "walk"
                }

                animate Blend a.St.Idle a.Walk.B 0 10

                label "walk"
                animate a.Walk.B 1 19
                playSound Sfx.FootStep
                animate a.Walk.B 20 37
                playSound Sfx.FootStep (Volume -8<Db>)

                Loop {
                    animate a.Walk.B 0 19
                    playSound Sfx.FootStep
                    animate a.Walk.B 20 37
                    playSound Sfx.FootStep (Volume -8<Db>)
                }
            }
        }

        let karaFrames = 4<frames>

        def STATE s.Jump.Neutral {
            stance Airborne
            category Movement
            require Grounded

            trigger {
                command U
                lenience 0<frames>
                skipRelease
                condition (FinalPosition.Y == 0)
            }

            transitions {
                before karaFrames
                before t.allSpecials
                before s.Jump.Forward
                before s.Jump.Backward
                after karaFrames t.airNormals
                t.airborneSpecials
                s.Dash.Air
            }

            next s.Jump.Landing

            action {
                On EachFrame { gain r.Stamina p.StaminaRecovery.Normal }

                On ActionBegin {
                    stance Stand
                    clear Friction
                    enable ThrowInvuln 4<frames>
                }
                // 4 pre-jump frames
                animate a.Jump.Neutral.Start 0 3
                stance Default

                playSound Sfx.Jump
                playVoice v.Jump (PlayRate 90<percent>)
                effect Vfx.Dust [ Rotate(Axis.Z, -90.<deg>); Scale(Axis.XYZ, 1.5) ]

                set Gravity p.Gravity
                set Vel.Y p.Jump.VerticalSpeed

                On ActionEnd { log "Jump Neutral Ended!" }

                On Landing {
                    log "Landed!"
                    exit
                }

                animate a.Jump.Neutral.Air 1 40
                Loop { frame }
            }
        }

        def STATE s.Jump.Forward {
            stance Airborne
            category Movement
            require Grounded

            trigger {
                command UF
                lenience 0<frames>
                skipRelease
                condition (var Position.Y == 0)
            }

            transitions {
                before karaFrames t.allSpecials
                after karaFrames t.airNormals
                t.airborneSpecials
                s.Dash.Air
            }

            next s.Jump.Landing

            action {
                On EachFrame { gain r.Stamina p.StaminaRecovery.Normal }

                On ActionBegin {
                    stance Stand
                    clear Friction
                    enable ThrowInvuln 4<frames>
                }
                // 4 pre-jump frames
                animate a.Jump.Forward.Start 0 3
                stance Default

                effect Vfx.Dust [ Rotate(Axis.Z, -105.<deg>); Scale(Axis.XYZ, 1.5) ]
                playSound Sfx.Jump
                playVoice v.Jump (PlayRate 90<percent>)

                set Gravity p.Gravity
                set Vel.Y p.Jump.VerticalSpeed
                set Vel.X p.Jump.ForwardSpeed

                On Landing { exit }

                animate a.Jump.Forward.Air 1 40
                Loop { frame }
            }
        }

        def STATE s.Jump.Backward {
            stance Airborne
            category Movement
            require Grounded

            trigger {
                command UB
                lenience 0<frames>
                skipRelease
                condition (var Position.Y == 0)
            }

            transitions {
                before karaFrames t.allSpecials
                after karaFrames t.airNormals
                s.Sp.DiveKick.EX
                s.Dash.Air
            }

            next s.Jump.Landing

            action {
                On EachFrame { gain r.Stamina p.StaminaRecovery.Slow }

                On ActionBegin {
                    stance Stand
                    clear Friction
                    enable ThrowInvuln 4<frames>
                }
                // 4 pre-jump frames
                animate a.Jump.Backward.Start 0 3
                stance Default

                effect Vfx.Dust [ Rotate(Axis.Z, -75.<deg>); Scale(Axis.XYZ, 1.5) ]
                playSound Sfx.Jump
                playVoice v.Jump (PlayRate 90<percent>)

                set Gravity p.Gravity
                set Vel.Y p.Jump.VerticalSpeed
                set Vel.X p.Jump.BackwardSpeed

                On Landing { exit }

                animate a.Jump.Backward.Air 1 40
                Loop { frame }
            }
        }

        let cancelableStart = var ()

        def STATE s.Jump.Landing {
            stance Stand
            category Movement
            allow Meta.Block.All When cancelableStart

            transitions {
                condition cancelableStart
                after 1<frames> t.allAttacks
                after 1<frames> s.Cr.Neutral
            }

            action {
                On ActionBegin {
                    stop

                    If(Query.LastCategory Hitstun) {
                        set cancelableStart
                        disable HurtBox
                        pass
                    }

                    set cancelableStart (Query.LastState(t.allJumps, s.Dash.Air))
                    Unless(cancelableStart) { phase Recovery }
                }

                call "LandEffect"

                // 3 landing recovery frames
                animate a.Jump.Landing 1 3
            }
        }

        def FUNC "LandEffect" {
            playSound Sfx.Landing
            effect Vfx.Dust Floor [ Translate(Axis.X, -30); Scale(Axis.XYZ, 0.8); Rotate(Axis.Z, -15.<deg>) ]
            effect Vfx.Dust Floor [ Translate(Axis.X, 30); Scale(Axis.XYZ, 0.8); Rotate(Axis.Z, -165.<deg>) ]
        }

        def STATE s.Dash.F {
            stance Stand
            category Movement

            trigger { command F F }
            trigger { command Extra1 }

            transitions {
                before karaFrames t.allSpecials
                between (8<frames>, 12<frames>) s.System.DashBreak
            }

            action {
                On ActionBegin {
                    clear Acc.X
                    clear Vel.X
                }

                On ActionEnd { stop }
                On EachFrame { gain r.Stamina p.StaminaRecovery.Fast }

                set Vel.X (20 %= p.DashSpeed)
                animate a.Dash.F 0 2

                set Vel.X (40 %= p.DashSpeed)
                animate a.Dash.F 3 5

                playSound Sfx.Dash
                effect Vfx.Dust At.Foot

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

            transitions { before karaFrames t.allSpecials }

            action {
                On ActionBegin {
                    clear Acc.X
                    clear Vel.X
                }

                On ActionEnd { stop }
                On EachFrame { gain r.Stamina p.StaminaRecovery.Slow }

                set Vel.X (20 %= p.BackdashSpeed)
                frame a.Dash.B 0
                frame a.Dash.B 1

                set Vel.X (40 %= p.BackdashSpeed)
                animate a.Dash.B 2 5

                playSound Sfx.Dash
                effect Vfx.Dust At.Foot [ Flip Axis.X ]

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
            condition (var Position.Y .>= 80)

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
