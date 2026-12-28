module PrototypeFighter.Scripts.Bot.WakeUpStates

open FGScript

let all =
    def PARTIAL {
        def STATE s.LyingDown.FaceUp {
            category KnockDown
            stance Airborne
            keepFacingSide
            next s.WakeUp.FaceUp

            let isHardKnockDown = CalcOp.HasFlag(Arg1, HitFlags.HardKnockDown)

            let isSoftKnockDown =
                CalcOp.HasFlag(Arg1, HitFlags.SoftKnockDown) .& !isHardKnockDown

            let fromThrow = Var.TakenHit.mode === AttackMode.Throw

            action {
                If isSoftKnockDown { exit }

                Unless(isHardKnockDown .| fromThrow) {
                    If(
                        Query.Input {
                            command U
                            lenience 6<frames>
                            window 10<frames>
                            mash false
                            releaseCheck
                            strict
                        }
                    ) {
                        log "DEBUG: Quick wake-up!"
                        changeState s.WakeUp.FaceUpQuick
                    }
                }

                Repeat Var.Entity.downFrames { frame a.LyingDown.FaceUp 0 }
                frame a.LyingDown.FaceUp 0 15<times>
                Unless isHardKnockDown { call "CheckRoll" }
            }
        }

        def STATE s.LyingDown.FaceDown {
            category KnockDown
            stance Airborne
            keepFacingSide
            next s.WakeUp.FaceDown

            let isHardKnockDown = CalcOp.HasFlag(Arg1, HitFlags.HardKnockDown)

            let isSoftKnockDown =
                CalcOp.HasFlag(Arg1, HitFlags.SoftKnockDown) .& !isHardKnockDown

            action {
                If isSoftKnockDown { exit }
                frame a.LyingDown.FaceDown 0 15<times>
                Repeat Var.Entity.downFrames { frame }
                Unless isHardKnockDown { call "CheckRoll" }
            }
        }

        def STATE s.WakeUp.FaceUp {
            category WakeUp
            stance Stand
            keepFacingSide
            action { animate a.WakeUp.FaceUp 1 30 }
        }

        def STATE s.WakeUp.FaceDown {
            category WakeUp
            stance Stand
            keepFacingSide
            action { animate a.WakeUp.FaceDown 1 30 }
        }

        def STATE s.WakeUp.FaceUpQuick {
            category WakeUp
            stance Stand

            action {
                bringToFront
                animate a.WakeUp.FaceUpQuick 1 30
            }
        }
    }
