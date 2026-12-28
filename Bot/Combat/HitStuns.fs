module PrototypeFighter.Scripts.Bot.HitStunStates

open FGScript
open PrototypeFighter.Scripts
open Macros

let all =
    def PARTIAL {
        def STATE s.HitStun.Stand.Legs {
            stance Stand
            category Hitstun
            updateDuringFrameStop
            condition (Args.HitStun.zone === HitZone.Legs)
            action { stopAnimate (Var.Entity.stunFrames + Var.stopFrames) a.HitStun.Stand.Legs 0 15 }
        }

        def STATE s.HitStun.Stand.Body {
            stance Stand
            category Hitstun
            updateDuringFrameStop
            condition (Args.HitStun.zone === HitZone.Body)
            action { stopAnimate (Var.Entity.stunFrames + Var.stopFrames) a.HitStun.Stand.Body 0 15 }
        }

        def STATE s.HitStun.Stand.Head {
            stance Stand
            category Hitstun
            updateDuringFrameStop
            condition (Args.HitStun.zone === HitZone.Head)
            action { stopAnimate (Var.Entity.stunFrames + Var.stopFrames) a.HitStun.Stand.Head 0 15 }
        }

        def STATE s.HitStun.Crouch {
            stance Crouch
            category Hitstun
            updateDuringFrameStop
            action { stopAnimate (Var.Entity.stunFrames + Var.stopFrames) a.HitStun.Crouch 0 15 }
        }

        def STATE s.HitStun.Crumple {
            stance Stand
            category Hitstun
            require Grounded
            updateDuringFrameStop
            meta Meta.HitStun.Special
            condition (Args.HitStun.flagged HitFlags.CausesCrumple)
            next s.HitStun.LandFront

            action {
                shakeFrame Var.stopFrames a.HitStun.Crumple 1 3<frames> 2.5
                animate a.HitStun.Crumple 2 15 2<times>
                animate a.HitStun.Crumple 16 45
                stance Airborne
                animate a.HitStun.Crumple 46 56
            }
        }

        def STATE s.HitStun.Stagger {
            stance Stand
            category Hitstun
            require Grounded
            updateDuringFrameStop
            meta Meta.HitStun.Special
            condition (Args.HitStun.flagged HitFlags.Stagger)

            let extraFrames = 24

            action {
                shakeFrame Var.stopFrames a.HitStun.Stagger 0 3<frames> 2.5
                fitAnimate (Var.Entity.stunFrames + extraFrames) a.HitStun.Stagger 1 40
            }
        }

        def STATE s.HitStun.Air.Default {
            stance Airborne
            category Hitstun
            updateDuringFrameStop
            next s.Jump.Landing

            let stunTime = var ()
            let stopTime = var ()

            action {
                On ActionBegin {
                    set Gravity p.Gravity
                    update Pos.Y (Max(num 15))
                    set Vel (-2, 14)
                }

                On ActionEnd { stop }

                If Var.Entity.isDead { changeState s.HitStun.Air.Die }
                set stunTime (Calc.Clamp(Var.Entity.stunFrames, num 1, num 12))
                set stopTime Var.stopFrames

                fitAnimate stopTime a.HitStun.KnockBack 1 14
                On Landing { exit }

                animate Blend (a.HitStun.KnockBack, num 14) (a.HitStun.Air.Flipout, num 10) stunTime 1<skip>
                animate a.HitStun.Air.Flipout 11 35
                Loop { frame a.HitStun.Air.Flipout 36 }
            }
        }

        def STATE s.HitStun.Air.Flipout {
            stance Airborne
            category Hitstun
            require Airborne
            meta Meta.HitStun.Special
            updateDuringFrameStop
            condition (Args.HitStun.flagged HitFlags.Flipout)
            next s.Jump.Landing

            action {
                On ActionBegin {
                    set Gravity p.Gravity
                    update Pos.Y (Max(num 10))
                    set Vel (-3, 12)
                }

                On ActionEnd {
                    clear Gravity
                    clear Vel
                }

                If Var.Entity.isDead { changeState s.HitStun.Air.Die }

                fitAnimate Var.stopFrames a.HitStun.Air.Flipout 1 5
                animate a.HitStun.Air.Flipout 6 25
                On Landing { exit }
                animate a.HitStun.Air.Flipout 26 35
                Loop { frame a.HitStun.Air.Flipout 36 }
            }
        }

        def STATE s.HitStun.Air.Die {
            stance Airborne
            category Hitstun
            require Airborne
            next s.HitStun.LandBack
            skipMeta

            action {
                On ActionBegin {
                    stop
                    disable HurtBox
                    update Pos.Y (Max(num 10))
                    set Gravity p.FallGravity
                    set Vel (-3, 10)
                }

                On Landing {
                    stop
                    exit
                }

                fitAnimate Var.Body.currentApexFrames a.HitStun.KnockBack 1 24
                animate a.HitStun.KnockBack 25 44
                Loop { frame }
            }
        }
    }
