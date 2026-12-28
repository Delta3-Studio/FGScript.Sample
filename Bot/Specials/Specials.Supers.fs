module PrototypeFighter.Scripts.Bot.Specials.SupersStates

open FGScript
open PrototypeFighter.Scripts
open PrototypeFighter.Scripts.Bot
open PrototypeFighter.Scripts.Macros

let all =
    def PARTIAL {
        def STATE s.Super.Fireball {
            stance Stand
            category Super
            cost r.Energy 300
            condition (!Query.Entity.OfType.Projectile())

            trigger {
                allowedGap 12<frames>
                command QCFx2 LP
                command QCFx2 MP
                command QCFx2 HP
            }

            attack {
                projectile
                unique
            }

            action {
                On ActionBegin {
                    playSound Sfx.ActivateSuper
                    enable FullyInvuln
                }

                On ActionEnd {
                    cameraReset
                    disable FullyInvuln
                }

                cameraFocus
                cameraZoom 150 20<frames> (0, -25)
                effect Vfx.DarkScreen { }

                phase Startup
                enable EntityFlags.UpdateDuringFreeze
                freeze 45<frames>

                animate a.Sp.Fireball 1 5

                effect Vfx.Fireball.Super {
                    Target.Self
                    At.Hand
                }

                playVoice "line_super1_start" (Pitch 2<percent>)

                fitAnimate (num 34) a.Sp.Fireball 6 12
                disable EntityFlags.UpdateDuringFreeze
                frame a.Sp.Fireball 13
                cameraReset
                playVoice "line_super1_act" (Pitch 2<percent>) (Volume 8<Db>)

                frame a.Sp.Fireball 15
                frame a.Sp.Fireball 18
                frame a.Sp.Fireball 20

                frame a.Sp.Fireball 25
                spawn "SuperFireball" At.Hint (args 16)
                frame a.Sp.Fireball 26
                playSound Sfx.Fireball
                effect Vfx.Fireball.Flash { At.Hand }
                frame a.Sp.Fireball 27

                phase Recovery
                disable FullyInvuln
                fitAnimate (num 78) a.Sp.Fireball 28 66
            }
        }
    }
