import bpy, bmesh, math
from mathutils import Vector, Matrix
from sv_common import *


def blade_mesh(name, side):
    sx = 1 if side == 'l' else -1
    cx = 0.172 * sx
    bm = bmesh.new()
    # foot pocket
    bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts:
        v.co = Vector((cx + v.co.x * 0.15, -0.06 + v.co.y * 0.24, 0.04 + v.co.z * 0.09))
    # blade grid
    NY, NX = 10, 4
    rows = []
    for j in range(NY + 1):
        t = j / NY
        y = -0.17 - 0.46 * t
        w = 0.07 + 0.05 * t * t * (3 - 2 * t) + 0.01 * t
        z = 0.025 - 0.05 * t * t
        row = []
        for i in range(NX + 1):
            u = i / NX * 2 - 1
            row.append(bm.verts.new(Vector((cx + u * w, y, z - 0.012 * (1 - abs(u)) * 0))))
        rows.append(row)
    for j in range(NY):
        for i in range(NX):
            bm.faces.new((rows[j][i], rows[j][i + 1], rows[j + 1][i + 1], rows[j + 1][i]))
    ob = mesh_from_bm(name, bm)
    return ob


def run():
    O = bpy.data.objects
    keep = {"SK_Military_Head1": "Dv_Head", "SK_Military_Male_Arms1_Gloves1": "Dv_Arms", "SK_Military_Shirt3": "Dv_WetsuitTop",
            "SK_Military_Pants2": "Dv_WetsuitBottom", "SK_Military_Boots3": "Dv_Boots", "SK_Military_Vest1": "Dv_BCD"}
    for o in list(O):
        if o.type == 'MESH' and o.name not in keep:
            bpy.data.objects.remove(o, do_unlink=True)
    for old, new in keep.items():
        O[old].name = new
        O[new].data.name = new
    head = O["Dv_Head"]
    suit = mat("Dv_Wetsuit", (0.015, 0.03, 0.06), 0.55)
    set_mat(O["Dv_WetsuitTop"], suit)
    set_mat(O["Dv_WetsuitBottom"], suit)
    set_mat(O["Dv_Boots"], mat("Dv_Boots", (0.02, 0.02, 0.025), 0.5))
    set_mat(O["Dv_BCD"], mat("Dv_BCD", (0.75, 0.28, 0.04), 0.6))
    arms = O["Dv_Arms"]
    for i, m in enumerate(arms.data.materials):
        if m and "Gloves" in m.name:
            arms.data.materials[i] = mat("Dv_Gloves", (0.02, 0.02, 0.025), 0.6)

    # eye centre from the eye material slot
    eye_slot = [i for i, m in enumerate(head.data.materials) if m and "Eyes" in m.name][0]
    ev = {v for p in head.data.polygons if p.material_index == eye_slot for v in p.vertices}
    pts = [head.data.vertices[i].co for i in ev]
    ez = sum(p.z for p in pts) / len(pts)
    ey = min(p.y for p in pts)
    info = {"eye_z": round(ez, 3), "eye_front_y": round(ey, 3)}
    face_front = min(v.co.y for v in head.data.vertices if abs(v.co.x) < 0.03 and abs(v.co.z - ez) < 0.05)
    info["face_front_y"] = round(face_front, 3)

    # ---- mask (rigid to head) ----
    frame = ellipsoid("Dv_MaskFrame", (0, face_front - 0.008, ez - 0.003), (0.078, 0.034, 0.05))
    set_mat(frame, mat("Dv_MaskFrame", (0.01, 0.01, 0.012), 0.5))
    glass = ellipsoid("Dv_MaskGlass", (0, face_front - 0.020, ez), (0.066, 0.030, 0.040))
    set_mat(glass, mat("Dv_MaskGlass", (0.5, 0.8, 0.9), 0.05, 0.0, 0.35))
    bpy.ops.mesh.primitive_torus_add(major_radius=0.1, minor_radius=0.009, major_segments=32, minor_segments=6, location=(0, 0.005, ez))
    strap = bpy.context.active_object
    strap.name = "Dv_MaskStrap"
    strap.scale = (1.12, 1.30, 0.8)
    bpy.ops.object.transform_apply(scale=True)
    set_mat(strap, mat("Dv_MaskFrame", (0.01, 0.01, 0.012)))
    for p in strap.data.polygons:
        p.use_smooth = True

    # ---- tank, valve, regulator (rigid) ----
    tank = cylinder("Dv_Tank", (0, 0.32, 1.27), 0.095, 0.62, 'Z', 28, 0.0)
    set_mat(tank, mat("Dv_Tank", (0.62, 0.66, 0.70), 0.35, 0.8))
    cap = ellipsoid("Dv_TankCap", (0, 0.32, 1.575), (0.095, 0.095, 0.05))
    set_mat(cap, mat("Dv_Tank", (0.62, 0.66, 0.70)))
    valve = cylinder("Dv_TankValve", (0, 0.32, 1.64), 0.028, 0.07, 'Z', 16)
    stage = cylinder("Dv_Regulator1", (0, 0.30, 1.68), 0.032, 0.09, 'X', 16)
    for o in (valve, stage):
        set_mat(o, mat("Dv_Metal", (0.75, 0.62, 0.20), 0.3, 1.0))
    band = cylinder("Dv_TankBand", (0, 0.32, 1.12), 0.1, 0.05, 'Z', 28)
    set_mat(band, mat("Dv_Boots", (0.02, 0.02, 0.025)))
    for o in (tank, cap, valve, stage, band):
        rigid(o, "spine_02")

    # ---- hose: tube from first stage over the right shoulder to the mouthpiece ----
    mouth = Vector((0.0, face_front - 0.004, ez - 0.075))
    path = [Vector((0.03, 0.30, 1.69)), Vector((0.11, 0.24, 1.72)), Vector((0.145, 0.10, 1.70)), Vector((0.12, -0.04, 1.665)),
            Vector((0.07, -0.095, 1.655)), mouth + Vector((0.02, 0.0, 0.0))]
    cu = bpy.data.curves.new("Dv_HoseCurve", 'CURVE')
    cu.dimensions = '3D'
    cu.bevel_depth = 0.011
    cu.bevel_resolution = 4
    cu.resolution_u = 10
    sp = cu.splines.new('NURBS')
    sp.points.add(len(path) - 1)
    for p, c in zip(sp.points, path):
        p.co = (c.x, c.y, c.z, 1)
    sp.order_u = 4
    sp.use_endpoint_u = True
    hose = bpy.data.objects.new("Dv_Hose", cu)
    link(hose)
    bpy.ops.object.select_all(action='DESELECT')
    hose.select_set(True)
    bpy.context.view_layer.objects.active = hose
    bpy.ops.object.convert(target='MESH')
    hose = O["Dv_Hose"]
    set_mat(hose, mat("Dv_Hose", (0.03, 0.03, 0.04), 0.6))
    for p in hose.data.polygons:
        p.use_smooth = True
    # weights along the tube: back -> spine_03, front -> head
    for g in list(hose.vertex_groups):
        hose.vertex_groups.remove(g)
    gs = hose.vertex_groups.new(name="spine_03")
    gn = hose.vertex_groups.new(name="neck_01")
    gh = hose.vertex_groups.new(name="head")
    for v in hose.data.vertices:
        y = v.co.y
        if y > 0.22:
            gs.add([v.index], 1.0, 'REPLACE')
        elif y > 0.10:
            t = (0.22 - y) / 0.12
            gs.add([v.index], 1 - t, 'REPLACE'); gn.add([v.index], t, 'REPLACE')
        elif y > 0.0:
            t = (0.10 - y) / 0.10
            gn.add([v.index], 1 - t, 'REPLACE'); gh.add([v.index], t, 'REPLACE')
        else:
            gh.add([v.index], 1.0, 'REPLACE')
    skin_to_armature(hose)
    mp = ellipsoid("Dv_Mouthpiece", (mouth.x, mouth.y, mouth.z), (0.026, 0.02, 0.016))
    set_mat(mp, mat("Dv_Hose", (0.03, 0.03, 0.04)))
    for o in (frame, glass, strap, mp):
        rigid(o, "head")

    # ---- fins (rigid to the foot bones) ----
    fins = []
    for s in ('l', 'r'):
        f = blade_mesh("Dv_Fin_" + s, s)
        bpy.ops.object.select_all(action='DESELECT')
        f.select_set(True)
        bpy.context.view_layer.objects.active = f
        mod = f.modifiers.new("Solid", 'SOLIDIFY')
        mod.thickness = 0.012
        bpy.ops.object.modifier_apply(modifier="Solid")
        set_mat(f, mat("Dv_Fins", (0.03, 0.45, 0.65), 0.35))
        rigid(f, "foot_" + s)
        fins.append(f)

    # ---- normalise deformable meshes ----
    for o in [head, arms, O["Dv_WetsuitTop"], O["Dv_WetsuitBottom"], O["Dv_Boots"], O["Dv_BCD"], hose]:
        normalize_all(o)
    info["unweighted"] = {o.name: unweighted(o) for o in bpy.data.objects if o.type == 'MESH'}
    info["tris"] = sum(len(p.vertices) - 2 for o in bpy.data.objects if o.type == 'MESH' for p in o.data.polygons)
    return info
