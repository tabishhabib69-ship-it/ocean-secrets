import math
from mathutils import Vector
from anim_lib import *

TAU = 2 * math.pi
S = math.sin
C = math.cos


def kick(r, ph, A, knee0, knee_a, ankle0, ankle_a, lag=0.7):
    for side, o in (('Left', 0.0), ('Right', math.pi)):
        p = ph + o
        r.add(side + 'UpperLeg', A * S(p), 2.0 if side == 'Left' else -2.0, 0)
        r.add(side + 'LowerLeg', knee0 + knee_a * S(p + lag + 1.2), 0, 0)
        r.add(side + 'Foot', ankle0 + ankle_a * S(p - 0.6), 0, 0)


def swim(pitch, A, ankle0, arm_adduct, elbow, undul, head_up, arm_amp=8, spine_rz=2.0):
    def fn(r, i, N):
        ph = TAU * i / N
        r.add('Hips', pitch + undul * 0.7 * S(ph - 0.4), 1.0 * S(ph), spine_rz * S(ph + 0.5))
        r.add('Spine', undul * S(ph - 0.8), 0, -spine_rz * 0.8 * S(ph + 0.5))
        r.add('Chest', undul * 0.7 * S(ph - 1.3), 0, -spine_rz * 0.6 * S(ph + 0.5))
        r.add('Neck', -head_up * 0.4, 0, 0)
        r.add('Head', -head_up * 0.6, 0, 0)
        kick(r, ph, A, 14 + A * 0.15, 10 + A * 0.3, ankle0, 8)
        r.addLR('UpperArm', 0, arm_adduct, 0)
        r.add('LeftUpperArm', arm_amp * S(ph + 1.6), 0, 0)
        r.add('RightUpperArm', arm_amp * S(ph + 1.6 + math.pi), 0, 0)
        r.addLR('LowerArm', -elbow, 0, 0)
        r.add('LeftLowerArm', -4 * S(ph + 2.4), 0, 0)
        r.add('RightLowerArm', -4 * S(ph + 2.4 + math.pi), 0, 0)
        r.addLR('Hand', 0, 0, 0)
        r.hips_loc = Vector((0, 0, 0.012 * S(2 * ph)))
        return None
    return fn


def tread(r, i, N):
    ph = TAU * i / N
    r.add('Hips', -3 + 1.0 * S(ph), 1.5 * S(ph), 3 * S(2 * ph))
    r.add('Spine', 1.5 * S(ph + 0.5), 0, -2 * S(2 * ph))
    r.add('Chest', 1.0 * S(ph + 0.9), 0, -1.5 * S(2 * ph))
    r.add('Neck', 2, 0, 0)
    r.add('Head', 1, 1.0 * S(ph), 0)
    for side, o in (('Left', 0.0), ('Right', math.pi)):
        p = 2 * ph + o
        sgn = 1 if side == 'Left' else -1
        r.add(side + 'UpperLeg', -18 + 16 * S(p), sgn * (3 + 2 * C(p)), sgn * 2 * C(p))
        r.add(side + 'LowerLeg', 52 + 28 * C(p + 0.3), 0, 0)
        r.add(side + 'Foot', 24 + 8 * S(p - 0.5), 0, 0)
    # sculling arms
    for side, o in (('Left', 0.0), ('Right', math.pi)):
        sgn = 1 if side == 'Left' else -1
        p = 2 * ph + o
        r.add(side + 'UpperArm', 8 * C(p), sgn * (36 + 8 * S(p)), 0)
        r.add(side + 'LowerArm', -(34 + 10 * S(p + 1.0)), 0, 0)
        r.add(side + 'Hand', 0, 0, sgn * 12 * S(p))
    r.hips_loc = Vector((0, 0, 0.035 * S(ph)))
    return None


dive_down = swim(150, 22, 30, 12, 18, 3.0, 22, 6)
ascend = swim(32, 22, 30, 16, 22, 3.0, -8 if False else 18, 6)
swim_forward = swim(88, 20, 30, 18, 20, 3.5, 20, 8)
swim_fast = swim(84, 34, 36, 6, 6, 5.0, 24, 4, 3.0)
