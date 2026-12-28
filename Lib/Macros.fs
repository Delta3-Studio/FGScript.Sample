module PrototypeFighter.Scripts.Macros

open FGScript

let fitAnimate (amount: Val) (animationName: string) (first: int) (last: int) =
    let counter = var ()
    let extra = var ()
    let stepSize = var ()
    let frameStep = var ()
    let frameIdx = var ()
    let animSize = var ()
    let givenSize = num (last - first + 1)
    let partialIdx = var ()

    def MACRO {
        set counter 0
        set animSize amount

        If(animSize .> givenSize) {
            set stepSize (Calc.Floor(animSize / givenSize))
            update stepSize (Clamp(One, MaxValue))
            set extra (animSize % givenSize)

            While(counter .< givenSize) {
                set frameIdx (counter + first)
                set frameStep stepSize

                If(extra .> 0) {
                    inc frameStep
                    dec extra
                }

                For frameStep Into partialIdx {
                    pose animationName frameIdx
                    advancePose partialIdx frameStep
                    frame
                }

                inc counter
            }
        }

        Else {
            set extra (givenSize - animSize)
            set frameIdx first

            While(counter .< animSize) {
                frame animationName frameIdx

                If(extra .> 0) {
                    dec extra
                    inc frameIdx
                }

                inc frameIdx
                inc counter
            }
        }
    }

let stopAnimate (amount: Val) (animationName: string) (first: int) (last: int) =
    let stopCount = 2
    let newAmount = var ()

    def MACRO {
        set newAmount (Calc.Max(amount - stopCount, Zero))
        frame animationName first (Times.cast stopCount)
        fitAnimate newAmount animationName first last
    }

let shakeFrame (amount: Val) (animationName: string) (frameNum: int) (freezeFrames: FrameCount) (offset: double) =
    let counter = var ()
    let frameCounter = var ()
    let totalFrames = var ()
    let currOffset = var ()
    let leftPos = var ()
    let rightPos = var ()
    let breakCond = counter .< totalFrames

    def MACRO {
        set totalFrames amount
        set currOffset (var Offset.X)
        set leftPos (currOffset - offset)
        set rightPos (currOffset + offset)
        clear counter

        While(breakCond) {
            clear frameCounter
            set Offset.X leftPos

            While(breakCond .& (frameCounter .< (int freezeFrames))) {
                frame animationName frameNum
                inc counter
                inc frameCounter
            }

            clear frameCounter
            set Offset.X rightPos

            While(breakCond .& (frameCounter .< (int freezeFrames))) {
                frame animationName frameNum
                inc counter
                inc frameCounter
            }
        }

        set Offset.X currOffset
    }

let animateBend (amount: Val) (animationName: string) (frameNum: int) (boneName: string) (bendDeg: Val) =
    let deg = var ()
    let step = var ()
    let bend = var ()
    let total = var ()
    let mid = var ()

    def MACRO {
        set total amount
        set mid (total / 2)
        set deg bendDeg

        For total Into step {
            If(step .< mid) { set bend (Calc.Easing(deg, EasingFn.QuinticOut, Calc.RemapUnit(step, Zero, mid))) }
            Else { set bend (Calc.Easing(deg, EasingFn.QuadraticIn, Calc.RemapUnitInv(step, mid, total))) }

            pose animationName frameNum
            rotateBone boneName Axis.XY bend
            frame
        }
    }
