"""Local-only review server with MP4 byte ranges for exact browser seeking."""
import argparse
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from functools import partial
import re
from inspect_assets import OUT

class ReviewHandler(SimpleHTTPRequestHandler):
    def send_head(self):
        self.remaining=None
        path=self.translate_path(self.path)
        if not self.path.split('?')[0].endswith('.mp4'):
            return super().send_head()
        try:
            f=open(path,'rb')
        except OSError:
            self.send_error(404); return None
        import os
        size=os.fstat(f.fileno()).st_size
        start,end=0,size-1
        request_range=self.headers.get('Range')
        if request_range:
            m=re.fullmatch(r'bytes=(\d*)-(\d*)',request_range)
            if not m or (not m[1] and not m[2]):
                f.close(); self.send_error(416); return None
            if m[1]:
                start=int(m[1]); end=min(int(m[2]) if m[2] else end,end)
            else:start=max(0,size-int(m[2]))
            if start>end or start>=size:
                f.close(); self.send_response(416); self.send_header('Content-Range',f'bytes */{size}'); self.send_header('Content-Length','0'); self.end_headers(); return None
            self.send_response(206)
            self.send_header('Content-Range',f'bytes {start}-{end}/{size}')
        else:self.send_response(200)
        self.send_header('Content-Type','video/mp4')
        self.send_header('Accept-Ranges','bytes')
        self.send_header('Content-Length',str(end-start+1))
        self.end_headers()
        self.remaining=end-start+1
        f.seek(start)
        return f

    def copyfile(self,source,outputfile):
        if self.remaining is None:return super().copyfile(source,outputfile)
        remaining=self.remaining
        try:
            while remaining:
                block=source.read(min(256*1024,remaining))
                if not block:break
                outputfile.write(block); remaining-=len(block)
        except (ConnectionResetError,BrokenPipeError):pass

if __name__=='__main__':
    ap=argparse.ArgumentParser(); ap.add_argument('--port',type=int,default=8770); args=ap.parse_args()
    server=ThreadingHTTPServer(('127.0.0.1',args.port),partial(ReviewHandler,directory=str(OUT)))
    print(f'http://127.0.0.1:{args.port}/review.html',flush=True)
    server.serve_forever()
