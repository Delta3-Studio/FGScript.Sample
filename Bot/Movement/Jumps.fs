module PrototypeFighter.Scripts.Bot.Movement.JumpStates

open FGScript
open PrototypeFighter.Scripts
open PrototypeFighter.Scripts.Bot

let all =
    def PARTIAL {
        def STATE s.Jump.Neutral {
            stance Airborne
            category Movement
            require Grounded

            trigger {
                command U
                lenience 0<frames>
                skipRelease
                condition (FinalPos.Y == 0)
            }

            transitions {
                before p.KaraFrames
                before t.allSpecials
                before s.Jump.Forward
                before s.Jump.Backward
                after p.KaraFrames t.airNormals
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

                effect Vfx.Dust { transform (Rotate(Axis.Z, -90.<deg>)) (Scale(Axis.XYZ, 1.5)) }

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
                condition (var Pos.Y == 0)
            }

            transitions {
                before p.KaraFrames t.allSpecials
                after p.KaraFrames t.airNormals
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

                effect Vfx.Dust { transform (Rotate(Axis.Z, -105.<deg>)) (Scale(Axis.XYZ, 1.5)) }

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
                condition (var Pos.Y == 0)
            }

            transitions {
                before p.KaraFrames t.allSpecials
                after p.KaraFrames t.airNormals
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

                effect Vfx.Dust { transform (Rotate(Axis.Z, -75.<deg>)) (Scale(Axis.XYZ, 1.5)) }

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

            effect Vfx.Dust {
                Floor
                transform (Translate(Axis.X, -30)) (Scale(Axis.XYZ, 0.8)) (Rotate(Axis.Z, -15.<deg>))
            }

            effect Vfx.Dust {
                Floor
                transform (Translate(Axis.X, 30)) (Scale(Axis.XYZ, 0.8)) (Rotate(Axis.Z, -165.<deg>))
            }
        }
    }
