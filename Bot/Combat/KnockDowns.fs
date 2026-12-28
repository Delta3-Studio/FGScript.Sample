module PrototypeFighter.Scripts.Bot.KnockDownStates

open FGScript
open PrototypeFighter.Scripts
open Macros

let all =
    def PARTIAL {
        def STATE s.HitStun.LandBack {
            category KnockDown
            stance Airborne
            keepFacingSide
            next s.LyingDown.FaceUp (args Args.HitStun.hitFlags)

            action {
                On ActionBegin {
                    If(
                        Args.HitStun.flagged HitFlags.GroundBounce
                        .& !Query.LastState(s.HitStun.GroundBounce)
                    ) {
                        changeState s.HitStun.GroundBounce Args.Forward
                    }

                    clear Pos.Y
                    clear Vel.Y
                }

                frame a.HitStun.KnockDown 12
                call "KnockLand" (args (Args.HitStun.flagged HitFlags.HardKnockDown))
                animate a.HitStun.KnockDown 13 20
            }
        }

        def STATE s.HitStun.LandFront {
            category KnockDown
            stance Airborne
            keepFacingSide
            next s.LyingDown.FaceDown (args Args.HitStun.hitFlags)

            action {
                On ActionBegin { clear Pos.Y }
                frame a.HitStun.Crumple 57
                call "KnockLand" (args (Args.HitStun.flagged HitFlags.HardKnockDown))
                animate a.HitStun.Crumple 58 65
            }
        }

        def FUNC "KnockLand" {
            clear Acc
            clear Vel.X

            effect Vfx.Dust {
                Floor
                transform (Translate(Axis.X, -50)) (Rotate(Axis.Z, -15.<deg>))
            }

            effect Vfx.Dust {
                Floor
                transform (Translate(Axis.X, 50)) (Rotate(Axis.Z, -165.<deg>))
            }

            If(IsTrue Arg1) {
                notify Notifications.HardKnockDown
                playSound Sfx.KnockDown.Hard (Volume -6<Db>)
            }

            Else { playSound Sfx.KnockDown.Soft (Volume -6<Db>) }
        }

        def STATE s.HitStun.KnockDown {
            stance Stand
            category Hitstun
            updateDuringFrameStop
            pushDuringFrameStop
            meta Meta.HitStun.Special
            condition (Args.HitStun.flagged HitFlags.Sweep)
            next s.HitStun.LandBack Args.Forward

            action {
                On ActionBegin {
                    clear Pos.Y
                    stop
                }

                stopAnimate Var.stopFrames a.HitStun.KnockDown 1 6
                animate a.HitStun.KnockDown 7 11
            }
        }

        def STATE s.HitStun.KnockBack {
            stance Airborne
            category Hitstun
            meta Meta.HitStun.Special
            condition (Args.HitStun.flagged HitFlags.KnockBack)
            next s.HitStun.LandBack Args.Forward

            action {
                On ActionBegin {
                    update Pos.Y (Max(num 10))
                    set Var.Body.anchored
                }

                On TouchWall {
                    If(
                        Args.HitStun.flagged HitFlags.WallBounce
                        .& !Query.HasHitFlagsInCombo(HitFlags.WallBounce)
                        .& !Var.Entity.isDead
                    ) {
                        requestState s.HitStun.WallBounce Args.Forward
                    }
                }

                On TouchCorner {
                    If(
                        Args.HitStun.flagged HitFlags.WallSplat
                        .& (Query.HitFlagsComboOccurrences(HitFlags.WallSplat) .< 3)
                        .& !Var.Entity.isDead
                    ) {
                        requestState s.HitStun.WallSplat Args.Forward
                    }
                }

                If(Var.TakenHit.arg Arg1 != 0) { log "Custom hit value" (Var.TakenHit.arg Arg1) }

                animate a.HitStun.KnockBack 1 4
                clear Var.Body.anchored
                On Landing { exit }
                fitAnimate Var.Body.currentApexFrames a.HitStun.KnockBack 5 24
                animate a.HitStun.KnockBack 25 44
                Loop { frame }
            }
        }

        def STATE s.HitStun.KnockUp {
            stance Airborne
            category Hitstun
            meta Meta.HitStun.Special
            condition (Args.HitStun.flagged HitFlags.KnockUp)
            next s.HitStun.LandBack Args.Forward

            action {
                On ActionBegin {
                    update Pos.Y (Max(num 15))
                    set Var.Body.anchored
                }

                animate a.HitStun.KnockUp 1 4
                clear Var.Body.anchored
                On Landing { exit }
                fitAnimate Var.Body.currentApexFrames a.HitStun.KnockUp 5 24
                animate a.HitStun.KnockUp 25 44
                Loop { frame }
            }
        }

        def STATE s.HitStun.GroundBounce {
            stance Airborne
            category Hitstun
            skipMeta
            next s.HitStun.LandBack Args.Forward

            action {
                On ActionBegin {
                    stop
                    clear Pos.Y
                }

                frame a.HitStun.GroundBounce 0
                call "KnockLand"
                screenShake 10<frames> (3, 5)
                pause 3<frames>
                animate a.HitStun.GroundBounce 1 2
                set Gravity 0.85
                set Vel.Y 12
                On Landing { exit }
                animate a.HitStun.GroundBounce 3 12
                Repeat Var.Body.currentApexFrames { frame a.HitStun.GroundBounce 12 }
                frame a.HitStun.GroundBounce 12
                fitAnimate Var.Body.currentFallFrames a.HitStun.GroundBounce 13 21
                Loop { frame }
            }
        }

        def STATE s.HitStun.WallBounce {
            stance Airborne
            category Hitstun
            skipMeta
            next s.HitStun.LandFront Args.Forward

            action {
                On ActionBegin { stop }
                playSound Sfx.KnockDown.Hard
                pose a.HitStun.WallBounce 0
                sub Origin.Y 30
                If(FinalPos.Y .< 80) { set FinalPos.Y 80 }

                effect Vfx.WallHit {
                    ClosestWall 80
                    transform (Rotate(Axis.Y, 75.<deg>))
                }

                frame

                screenShake 20<frames> (4, 6)
                pause 6<frames>
                animate a.HitStun.WallBounce 0 2

                launchTo
                    (Query.Entity.Fallback(Args.HitStun.source, Var.TakenHit.owner))
                    45<frames>
                    (LaunchArgs(Gravity = p.SlowGravity, MinDistance = 250, Height = 80, Offset = (100.0, 0.0)))

                On Landing { exit }
                fitAnimate Var.Body.currentApexFrames a.HitStun.WallBounce 3 30

                animate a.HitStun.WallBounce 31 62
                Loop { frame }
            }
        }

        def STATE s.HitStun.WallSplat {
            stance Airborne
            category Hitstun
            skipMeta
            next s.HitStun.LandFront Args.Forward
            condition (var Pos.Y .>= 20)

            action {
                On ActionBegin { stop }
                playSound Sfx.KnockDown.Soft
                pose a.HitStun.WallBounce 0
                sub Origin.Y 30
                If(FinalPos.Y .< 80) { set FinalPos.Y 80 }

                effect Vfx.WallHit {
                    ClosestWall 80
                    transform (Rotate(Axis.Y, 75.<deg>))
                }

                frame

                screenShake 20<frames> 3
                pause 6<frames>
                animate a.HitStun.WallBounce 1 10
                set Gravity 0.25

                On Landing {
                    clearEvent
                    goto "landed"
                }

                fitAnimate Var.Body.currentFallFrames a.HitStun.WallBounce 10 12
                Loop { frame }

                label "landed"
                clear Origin.Y
                clear Pos.Y
                fitAnimate (num 30) a.HitStun.Crumple 19 56
            }
        }

        def STATE s.HitStun.Air.SpikedDown {
            stance Airborne
            category Hitstun
            require Airborne
            updateDuringFrameStop
            meta Meta.HitStun.Special
            condition (Args.HitStun.flagged HitFlags.SpikeDown)
            next s.HitStun.LandBack Args.Forward

            let roll = var ()

            action {
                On ActionBegin {
                    set Gravity (p.Gravity * 2.)
                    set Vel (-8, -20)
                    clear roll
                }

                On EachPose { rotateBone bones.Hips roll }

                On EachFrame { set roll (Calc.Remap(Var.currentFrame, num 1, num 6, num 0, num -45)) }

                On ActionEnd {
                    clear Gravity
                    clear Vel
                }

                fitAnimate Var.stopFrames a.HitStun.KnockBack 1 6

                On Landing { exit }

                animate a.HitStun.KnockBack 7 24
                Loop { frame a.HitStun.KnockBack 25 }
            }
        }
    }
