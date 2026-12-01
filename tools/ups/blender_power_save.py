# Blender startup script (copied into Blender's scripts/startup folder).
# Every 5 s it looks for the power-out flag. If the flag is newer than this Blender session,
# it saves the open file (or a recovery copy if the file was never saved).
import bpy, os, time
FLAG = "D:/Game Dev/Dopamine Factory/chat-log/power-out.flag"
RECOVER = "D:/Game Dev/Dopamine Factory/chat-log/blender-power-out-recover.blend"
START = time.time()
done = False

def _check():
    global done
    if done or not os.path.exists(FLAG) or os.path.getmtime(FLAG) < START:
        return 5.0
    done = True
    try:
        if bpy.data.filepath:
            bpy.ops.wm.save_mainfile()
        else:
            bpy.ops.wm.save_as_mainfile(filepath=RECOVER, copy=True)
    except Exception as e:
        print("power-out save failed:", e)
    return None

def register():
    bpy.app.timers.register(_check, first_interval=5.0, persistent=True)

def unregister():
    if bpy.app.timers.is_registered(_check):
        bpy.app.timers.unregister(_check)
