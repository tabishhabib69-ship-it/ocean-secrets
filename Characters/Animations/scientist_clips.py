import math
from mathutils import Vector
from anim_lib import *

TAU = 2 * math.pi
FOOT_X = 0.10


def base_pose(r):
    r.addLR('UpperArm', 0, 22, 0)
    r.addLR('LowerArm', -10, 0, 0)
    r.addLR('Hand', 0, 0, 0)


def ankle_z(p):
    if p > 0:
        return 0.04 + 0.132 * math.sin(D2R(24 + p))
    return 0.095 * math.cos(D2R(p))


def idle(r, i, N):
    ph = TAU * i / N
    base_pose(r)
    r.add('Chest', 1.8 * math.sin(ph), 0, 0.6 * math.sin(ph + 1))
    r.add('Spine', 0.8 * math.sin(ph), 0.9 * math.sin(ph + 2.0), 0)
    r.add('Hips', 0, 1.2 * math.sin(ph), 0.8 * math.sin(ph + 1.0))
    r.add('Neck', -0.8 * math.sin(ph), 0, -0.8 * math.sin(ph + 1))
    r.add('Head', -0.5 * math.sin(ph) + 1.0, -0.8 * math.sin(ph + 2.0), 0)
    r.addLR('Shoulder', 0, -1.3 * math.sin(ph), 0)
    r.addLR('UpperArm', 0.9 * math.sin(ph + 0.6), 0.6 * math.sin(ph), 0)
    r.addLR('LowerArm', -1.0 * math.sin(ph + 0.9), 0, 0)
    r.hips_loc = Vector((0.004 * math.sin(ph), 0, -0.003 + 0.003 * math.cos(2 * ph)))
    # feet planted (relaxed stance, slight toe-out)
    z = ankle_z(0)
    sway = r.hips_loc.x
    return {'Left': (Vector((FOOT_X, 0, z)), 6, 0), 'Right': (Vector((-FOOT_X, 0, z)), -6, 0)}


def gait(r, i, N, run=False):
    u0 = i / N
    base_pose(r)
    if not run:
        T_st, s, H0, bob, lift = 0.6, 0.30, 0.884, -0.022, 0.09
        arm_sw, elbow, lean, yawp, yaws = 22, (14, 6), 3, 6, 5
        fx = FOOT_X
        sw_p = ([0, .3, .7, 1], [35, 12, -6, -12])
        mid = 0.3
        sway_a = 0.03
        st_p = lambda w: interp(w, [0, .12, .6, 1], [-12, 0, 0, 35])
    else:
        T_st, s, H0, bob, lift = 0.35, 0.42, 0.815, 0.04, 0.20
        arm_sw, elbow, lean, yawp, yaws = 38, (80, 25), 12, 8, 10
        fx = 0.085
        sw_p = ([0, .35, .75, 1], [32, 55, 10, -8])
        mid = 0.175
        sway_a = 0.012
        st_p = lambda w: interp(w, [0, .15, .55, 1], [-6, 3, 3, 32])
    ik = {}
    for side, off in (('Left', 0.0), ('Right', 0.5)):
        sgn = 1 if side == 'Left' else -1
        u = (u0 + off) % 1.0
        if u < T_st:
            w = u / T_st
            xf = s * (1 - 2 * w)
            p = st_p(w)
            z = ankle_z(p)
        else:
            w = (u - T_st) / (1 - T_st)
            xf = -s + 2 * s * smooth(w)
            p = interp(w, sw_p[0], sw_p[1])
            z = ankle_z(p) + lift * math.sin(math.pi * w) ** (1.0 if not run else 1.2)
        ik[side] = (Vector((sgn * fx, -xf, z)), sgn * 4 if not run else 0, p)
    # hips
    H = H0 - bob * math.cos(2 * TAU * (u0 - mid))
    sway = sway_a * math.cos(TAU * (u0 - mid))
    r.hips_loc = Vector((sway, 0, H - 0.92))
    ph = TAU * u0
    # left leg forward at u=0 -> left arm back
    la = math.cos(TAU * (u0 - 0.04))
    # pelvis / torso counter rotation
    yawv = -yawp * math.cos(ph - 0.1)
    r.add('Hips', lean * 0.4, 2.5 * math.sin(2 * ph) * 0 + (-3 if not run else -2) * math.cos(TAU * (u0 - mid)), yawv)
    r.add('Spine', lean * 0.3, 0, -yawv * 0.6 + yaws * 0.2 * math.cos(ph))
    r.add('Chest', lean * 0.3, 0, -yawv * 0.9)
    r.add('Neck', -lean * 0.3, 0, 0)
    r.add('Head', -lean * 0.4, 0, yawv * 0.4)
    # arms swing opposite to same-side leg
    r.add('LeftUpperArm', arm_sw * la, 0, 0)
    r.add('RightUpperArm', -arm_sw * la, 0, 0)
    r.add('LeftLowerArm', -(elbow[0] + elbow[1] * max(0, -la)) + 10 * (not run) * 0, 0, 0)
    r.add('RightLowerArm', -(elbow[0] + elbow[1] * max(0, la)), 0, 0)
    if run:
        r.addLR('UpperArm', -10, 8, 0)
    return ik


def walk(r, i, N):
    return gait(r, i, N, False)


def run(r, i, N):
    return gait(r, i, N, True)


def turn(sign):
    def fn(r, i, N):
        t = i / N
        base_pose(r)
        ang = sign * 90 * smooth((t - 0.05) / 0.9)
        r.add('Root', 0, 0, ang)
        # head leads, torso follows
        lead = sign * 22 * math.sin(math.pi * clamp(t / 0.8, 0, 1))
        r.add('Head', 0, 0, lead - 0)
        r.add('Neck', 0, 0, lead * 0.5)
        r.add('Chest', 0, 0, sign * 6 * math.sin(math.pi * t))
        r.addLR('UpperArm', 0, 0, 0)
        r.addLR('UpperArm', 6 * math.sin(math.pi * t) * sign, 0, 0)
        r.hips_loc = Vector((0, 0, -0.02 * math.sin(math.pi * t) ** 2))
        # stepping: 2 steps per foot, 45deg each
        def foot_ang(t, t0, t1, a0, a1):
            return a0 + (a1 - a0) * smooth((t - t0) / (t1 - t0))
        out = {}
        # sequence: R(first, 0.10-0.38 ->45), L(0.28-0.56 ->45), R(0.50-0.76 ->90), L(0.66-0.92 ->90)
        # for right turn leading foot is the left
        seq = {'Right': [(0.10, 0.38, 0, 45), (0.50, 0.76, 45, 90)],
               'Left': [(0.28, 0.56, 0, 45), (0.66, 0.92, 45, 90)]}
        if sign < 0:
            seq = {'Left': [(0.10, 0.38, 0, 45), (0.50, 0.76, 45, 90)],
                   'Right': [(0.28, 0.56, 0, 45), (0.66, 0.92, 45, 90)]}
        for side in ('Left', 'Right'):
            a = 0.0
            lift = 0.0
            cur = 0
            for (t0, t1, a0, a1) in seq[side]:
                if t >= t1:
                    cur = a1
                elif t >= t0:
                    cur = a0 + (a1 - a0) * smooth((t - t0) / (t1 - t0))
                    lift = 0.07 * math.sin(math.pi * (t - t0) / (t1 - t0))
                    break
                else:
                    cur = a0
                    break
            fa = sign * cur
            sgn = 1 if side == 'Left' else -1
            c, s_ = math.cos(D2R(fa)), math.sin(D2R(fa))
            lx, ly = sgn * FOOT_X, 0.0
            x = lx * c - ly * s_
            y = lx * s_ + ly * c
            out[side] = (Vector((x, y, ankle_z(0) + lift)), fa + sgn * 6, -8 * (lift > 0) * 0)
        return out
    return fn
