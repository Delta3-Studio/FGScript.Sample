module PrototypeFighter.Scripts.Bot.Specials.FireballStates

open FGScript
open PrototypeFighter.Scripts
open PrototypeFighter.Scripts.Bot

let all =
    def PARTIAL {
        def STATE s.Sp.Fireball.L {
            stance Stand
            category Special
            condition (!Query.Entity.OfType.Projectile())

            trigger {
                command QCF LP
                disallow U
            }

            attack {
                projectile
                light
            }

            transitions {
                t.specialDashCancellable
                chain t.allSupers
            }

            action {
                phase Startup
                animate a.Sp.Fireball 4 8
                playVoice v.Sp.Fireball (Pitch 2<percent>)

                animate a.Sp.Fireball 9 16
                frame a.Sp.Fireball 18
                frame a.Sp.Fireball 20

                frame a.Sp.Fireball 25
                spawn "Fireball" At.Hint (args 6)
                frame a.Sp.Fireball 33
                playSound Sfx.Fireball

                effect Vfx.Fireball.Flash { At.Hand }
                frame a.Sp.Fireball 34

                phase Recovery
                animate a.Sp.Fireball 35 66
            }
        }

        def STATE s.Sp.Fireball.M {
            stance Stand
            category Special
            condition (!Query.Entity.OfType.Projectile())

            trigger { command QCF MP }

            transitions {
                t.specialDashCancellable
                chain t.allSupers
            }

            attack {
                projectile
                light
            }

            action {
                phase Startup
                animate a.Sp.Fireball 6 10
                playVoice v.Sp.Fireball (Pitch 2<percent>)
                animate a.Sp.Fireball 11 15
                frame a.Sp.Fireball 18
                frame a.Sp.Fireball 20

                frame a.Sp.Fireball 25
                spawn "Fireball" At.Hint (args 8)
                frame a.Sp.Fireball 26
                playSound Sfx.Fireball
                effect Vfx.Fireball.Flash { At.Hand }
                frame a.Sp.Fireball 27

                phase Recovery
                animate a.Sp.Fireball 33 66
            }
        }

        def STATE s.Sp.Fireball.H {
            stance Stand
            category Special
            condition (!Query.Entity.OfType.Projectile())

            trigger { command QCF HP }

            transitions {
                t.specialDashCancellable
                chain t.allSupers
            }

            attack {
                projectile
                medium
            }

            action {
                phase Startup
                animate a.Sp.Fireball 6 10
                playVoice v.Sp.Fireball (Pitch 2<percent>)
                animate a.Sp.Fireball 11 15

                On EachPose { transformBone bones.Spine2 (Rotate(Axis.X, -20.0<deg>)) }

                frame a.Sp.Fireball 20
                frame a.Sp.Fireball 25
                spawn "Fireball" (Around(At.Foot, 150, 60<deg>)) 25<deg> (args 8)
                frame a.Sp.Fireball 26
                playSound Sfx.Fireball

                effect Vfx.Fireball.Flash {
                    At.Hand
                    transform (Translate(Axis.X, -5)) (Translate(Axis.Y, 20))
                }

                frame a.Sp.Fireball 27

                phase Recovery
                animate a.Sp.Fireball 33 66
            }
        }

        def STATE s.Sp.Fireball.EX {
            stance Stand
            category Special
            priority 1
            cost r.Energy 100
            condition (!Query.Entity.OfType.Projectile())

            trigger { command QCF PP }

            transitions { t.specialDashCancellable }

            attack {
                projectile
                unique
            }

            action {
                On ActionBegin {
                    aura Vfx.Auras.EX
                    playSound Sfx.ActivateEX
                }

                phase Startup
                animate a.Sp.Fireball 6 10
                playVoice v.Sp.Fireball (Pitch 2<percent>)
                animate a.Sp.Fireball 11 15
                frame a.Sp.Fireball 18
                frame a.Sp.Fireball 20

                frame a.Sp.Fireball 25
                spawn "FireballEX" At.Hint (args 10)
                frame a.Sp.Fireball 26
                playSound Sfx.Fireball
                effect Vfx.Fireball.Flash { At.Hand }
                frame a.Sp.Fireball 27

                phase Recovery
                clearAura Vfx.Auras.EX
                animate a.Sp.Fireball 33 66
            }
        }
    }
