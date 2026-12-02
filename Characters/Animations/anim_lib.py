import bpy, math
from mathutils import Euler, Matrix, Vector, Quaternion

D2R = math.radians
FPS = 30


def clamp(x, a, b):
    return max(a, min(b, x))


def smooth(w):
    w = clamp(w, 0, 1)
    return w * w * (3 - 2 * w)


def interp(x, xs, ys):
    if x <= xs[0]:
        return ys[0]
    for i in range(1, len(xs)):
        if x <= xs[i]:
            t = (x - xs[i - 1]) / (xs[i] - xs[i - 1])
            t = smooth(t)
            return ys[i - 1] + (ys[i] - ys[i - 1]) * t
    return ys[-1]


class Rig:
    def __init__(self, arm):
        self.arm = arm
        self.pb = arm.pose.bones
        self.rest = {b.name: b.matrix_local.to_3x3() for b in arm.data.bones}
        self.hips_rest = self.rest['Hips']
        self.hip_base = arm.data.bones['Hips'].head_local.copy()
        self.reset()

    def reset(self):
        self.eul = {}
        self.hips_loc = Vector((0, 0, 0))

    def add(self, name, rx=0, ry=0, rz=0):
        e = self.eul.get(name, (0, 0, 0))
        self.eul[name] = (e[0] + rx, e[1] + ry, e[2] + rz)

    def addLR(self, name, rx=0, ry=0, rz=0):
        """rx same both sides, ry/rz mirrored. name without side prefix."""
        self.add('Left' + name, rx, ry, rz)
        self.add('Right' + name, rx, -ry, -rz)

    def apply_fk(self):
        for pb in self.pb:
            pb.rotation_mode = 'QUATERNION'
            pb.rotation_quaternion = (1, 0, 0, 0)
            pb.location = (0, 0, 0)
        for n, (x, y, z) in self.eul.items():
            Dm = Euler((D2R(x), D2R(y), D2R(z)), 'XYZ').to_matrix()
            R = self.rest[n]
            self.pb[n].rotation_quaternion = (R.inverted() @ Dm @ R).to_quaternion()
        self.pb['Hips'].location = self.hips_rest.inverted() @ self.hips_loc
        bpy.context.view_layer.update()

    def aim(self, name, direction):
        pb = self.pb[name]
        m = pb.matrix.copy()
        cur3 = m.to_3x3()
        cury = (cur3 @ Vector((0, 1, 0))).normalized()
        q = cury.rotation_difference(direction.normalized())
        new3 = q.to_matrix() @ cur3
        M = new3.to_4x4()
        M.translation = m.translation
        pb.matrix = M
        bpy.context.view_layer.update()

    def leg_ik(self, side, ankle, yaw_deg=0.0, pitch_deg=0.0, pole=None):
        up = self.pb[side + 'UpperLeg']
        lo = self.pb[side + 'LowerLeg']
        ft = self.pb[side + 'Foot']
        hip = up.head.copy()
        L1 = up.bone.length
        L2 = lo.bone.length
        t = ankle - hip
        Dd = t.length
        Dm = (L1 + L2) * 0.9995
        if Dd > Dm:
            ankle = hip + t.normalized() * Dm
            t = ankle - hip
            Dd = Dm
        tn = t.normalized()
        cb = clamp((L1 * L1 + Dd * Dd - L2 * L2) / (2 * L1 * Dd), -1, 1)
        b = math.acos(cb)
        if pole is None:
            pole = Vector((0.12 if side == 'Left' else -0.12, -1, 0))
        p = pole - tn * pole.dot(tn)
        p.normalize()
        knee = hip + (tn * math.cos(b) + p * math.sin(b)) * L1
        self.aim(side + 'UpperLeg', knee - hip)
        self.aim(side + 'LowerLeg', ankle - knee)
        rest3 = self.rest[side + 'Foot']
        Rz = Matrix.Rotation(D2R(yaw_deg), 3, 'Z')
        Rx = Matrix.Rotation(D2R(pitch_deg), 3, 'X')
        M = (Rz @ Rx @ rest3).to_4x4()
        M.translation = ft.matrix.translation
        ft.matrix = M
        bpy.context.view_layer.update()

    def key(self, frame):
        for pb in self.pb:
            pb.keyframe_insert('rotation_quaternion', frame=frame, group=pb.name)
        self.pb['Hips'].keyframe_insert('location', frame=frame, group='Hips')


def new_action(arm, name):
    old = bpy.data.actions.get(name)
    if old:
        bpy.data.actions.remove(old)
    arm.animation_data_create()
    act = bpy.data.actions.new(name)
    arm.animation_data.action = act
    return act


def build(arm, name, N, fn, rig=None):
    """fn(rig, i, N) fills rig (add/addLR/hips_loc) and may return ik dict:
       {'Left': (ankle Vector, yaw, pitch), 'Right': (...)} applied after FK."""
    bpy.context.scene.render.fps = FPS
    rig = rig or Rig(arm)
    act = new_action(arm, name)
    for i in range(N + 1):
        rig.reset()
        ik = fn(rig, i, N)
        rig.apply_fk()
        if ik:
            for side, (ankle, yaw, pitch) in ik.items():
                rig.leg_ik(side, ankle, yaw, pitch)
        rig.key(i)
    sc = bpy.context.scene
    sc.frame_start = 0
    sc.frame_end = N
    for fc in act.fcurves if hasattr(act, 'fcurves') else []:
        for kp in fc.keyframe_points:
            kp.interpolation = 'BEZIER'
    return act
