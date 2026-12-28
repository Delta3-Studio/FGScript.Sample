module PrototypeFighter.Scripts.Bot.Projectiles

open PrototypeFighter.Scripts
open FGScript

let main = [
    def PROJECTILE "Fireball" {
        On INIT {
            log "BEGIN: Projectile - Speed:" (var Arg1)
            set Vel.X Arg1
            turn (var Rotation)
            send Signal.Parent (Calc.Random(0, 10))

            enable BoxLayer.Layer2
            Timer 3<frames> { disable BoxLayer.Layer2 }
        }

        On DESTROYED {
            effect Vfx.Fireball.Hit { transform (Scale(Axis.XYZ, 1.5)) }
            log "END: Projectile"
        }

        On DidContact { destroy }

        On LeaveScreen {
            log "LEAVE: Projectile" Position
            destroy
        }

        On Clash {
            log "CLASH: Projectile" Args.OnClash.entity
            playSound Sfx.Clash
            effect Vfx.Fireball.Hit { }
            If(Args.OnClash.priority .> Args.OnClash.otherPriority) { pass }
            destroy
        }

        On Signal.Parent { log "MSG: Parent " Arg1 Args.Last }

        On(Parent, Signal.Opponent) { log "OWNER: From Opponent" Arg1 Arg2 Args.Last }

        On(Parent, GotHit, GotThrown) {
            log "OWNER: Got-Hit"
            destroy
        }

        On(Parent, NEUTRAL) { log "OWNER: Is Neutral" }

        def STATE Root {
            attack {
                damage 70
                damage r.Stamina 18 OnBlock
                gain r.Energy 25
                set Stun.Level[3]
                set HitStopTaken 0<frames>
                set JuggleLimit p.JL.Specials
                set Air KnockBack (3, 9) p.Gravity
                hitEffect OriginPoint Vfx.HitEffect.Fire
            }

            action {
                On ActionBegin { loadParentStateInfo }
                frame 300<times>
                log "SPOIL: Projectile"
            }
        }
    }

    def PROJECTILE "FireballEX" {
        let hitCount = var ()

        On INIT {
            set Vel.X Arg1
            set hitCount 3

            enable BoxLayer.Layer2
            Timer 3<frames> { disable BoxLayer.Layer2 }
        }

        On DESTROYED { effect Vfx.Fireball.Hit { transform (Scale(Axis.XYZ, 1.5)) } }
        On DidContact { call "NextHit" }

        On LeaveScreen { destroy }

        On Clash {
            playSound Sfx.Clash
            effect Vfx.Fireball.Hit { }
            If(Args.OnClash.priority .> Args.OnClash.otherPriority) { pass }
            call "NextHit"
        }

        On(Parent, GotHit, GotThrown) { destroy }

        def FUNC "NextHit" {
            dec hitCount
            If(hitCount .<= Zero) { destroy }

            If(hitCount == One) {
                attack KnockBack (3.0, 9.6) 0.8
                attack Stun.Level[5]
                attack HitStopTaken 0<frames>
            }

            enable EntityFlags.SkipScaling
            hitAgain
        }

        def STATE Root {
            attack {
                damage 40
                damage r.Stamina 16 OnBlock
                gain r.Energy 10
                set Stun.Level[3]
                set JuggleLimit p.JL.ExSpecials
                set KnockBack (2, 6) 0.85
                pushback OnHit 30
                pushbackLinear
                hitEffect OriginPoint Vfx.HitEffect.Fire
            }

            action {
                On ActionBegin { loadParentStateInfo }
                On(DidHit, GotBlocked) { log "Available Hits" hitCount }
                frame 240<times>
            }
        }
    }

    def PROJECTILE "SuperFireball" {
        let hitCount = var ()
        let counterHit = var ()

        On INIT {
            set Vel.X Arg1
            set hitCount 5
            clear counterHit

            enable BoxLayer.Layer2
            Timer 3<frames> { disable BoxLayer.Layer2 }
        }

        On DESTROYED { effect Vfx.Fireball.Hit { transform (Scale(Axis.XYZ, 2.0)) } }
        On LeaveScreen { destroy }

        On(GotBlocked, DidArmorHit) { call "NextHit" }

        On DidHit {
            If(IsAny(Args.OnHit.reaction, [ HitReaction.Counter; HitReaction.Punish ])) {
                set counterHit
                log "Fireball on counter or punish" counterHit
            }

            call "NextHit"
        }

        On Clash {
            playSound Sfx.Clash
            effect Vfx.Fireball.Hit { }
            If(Args.OnClash.priority .> Args.OnClash.otherPriority) { pass }
            call "NextHit"
        }

        def FUNC "NextHit" {
            dec hitCount
            If(hitCount .<= Zero) { destroy }

            If(hitCount == One) {
                attack Stun.Level[6]
                attack HitStopTaken 0<frames>

                If counterHit {
                    attack KnockBack (25, 10) p.SlowGravity
                    enable HitFlags.WallBounce
                }

                Else {
                    attack KnockBack (5.0, 10) p.FallGravity
                    enable HitFlags.WallSplat
                }
            }

            enable EntityFlags.SkipScaling
            hitAgain
        }

        def STATE Root {
            category Super

            attack {
                damage 70
                damage r.Stamina 24 OnBlock
                maxScaling 30<percent>
                armorBreak
                set Stun.Level[5]
                set HitStopTaken (frames Stun.Level[5].HitStun)
                set KnockBack (2, 6) 0.85
                pushback OnHit 30
                pushbackLinear
                hitEffect OriginPoint Vfx.HitEffect.Fire
            }

            action {
                On ActionBegin { loadParentStateInfo }
                On DidContact { log "Available Hits" hitCount }
                frame 240<times>
            }
        }
    }
]
